using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Tien Lo Ky Duyen - Unity 6000.6.11f1 playable TEST scene.
/// Self-contained sample: six characters, idle, 3-frame run, jump and 6-frame Skill 1.
/// All sprites are Resources assets, making the test scene portable to a fresh checkout.
/// </summary>
public sealed class TienLoTestGame : MonoBehaviour
{
    private const float GroundY = -3.08f;
    private const float Gravity = -24f;
    private const float JumpSpeed = 10.4f;
    private const float RunSpeed = 5.25f;
    private const float SkillFrameSeconds = 0.10f;
    private const float DummyX = 12.6f;
    private const int Count = 6;

    private static readonly string[] AssetNames =
    {
        "Nam_01_LamQuang", "Nam_02_XichViem", "Nam_03_ThanhLoi",
        "Nu_01_TuLien", "Nu_02_HongLien", "Nu_03_ThanhNguyet"
    };
    private static readonly string[] Names =
    {
        "Nam: Lam Quang", "Nam: Xich Viem", "Nam: Thanh Loi",
        "Nu: Tu Lien", "Nu: Hong Lien", "Nu: Thanh Nguyet"
    };
    private static readonly Color[] Colors =
    {
        new Color(.35f,.73f,1f), new Color(1f,.36f,.25f),
        new Color(.31f,.90f,.73f), new Color(.78f,.43f,1f),
        new Color(1f,.45f,.68f), new Color(.31f,.95f,.96f)
    };

    private Sprite[,] _idle = new Sprite[Count, 1];
    private Sprite[,,] _run = new Sprite[Count, 2, 3];
    private Sprite[,] _jump = new Sprite[Count, 2];
    private Sprite[,,] _skill = new Sprite[Count, 2, 6];
    private SpriteRenderer _hero;
    private SpriteRenderer _dummy;
    private Camera _camera;
    private Transform _heroRoot;
    private float _heroX = 6.0f;
    private float _heroY = GroundY;
    private float _verticalVelocity;
    private int _facing = 1;
    private int _choice;
    private float _animClock;
    private float _skillClock;
    private float _cooldown;
    private bool _casting;
    private bool _hitApplied;
    private bool _moving;
    private bool _leftTouch;
    private bool _rightTouch;
    private bool _jumpTouch;
    private bool _attackTouch;
    private int _dummyHp = 100;
    private float _dummyDownTimer;
    private int _damageText;
    private float _damageTextTimer;
    private GUIStyle _headerStyle;
    private GUIStyle _smallStyle;
    private GUIStyle _buttonStyle;
    private Texture2D _panelTexture;
    private readonly System.Random _rng = new System.Random(92);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartTest()
    {
        if (FindFirstObjectByType<TienLoTestGame>() != null) return;
        var instance = new GameObject("TienLo_TestGame");
        instance.AddComponent<TienLoTestGame>();
        DontDestroyOnLoad(instance);
    }

    private Sprite LoadSprite(string n, string key)
    {
        return Resources.Load<Sprite>("Characters/" + n + "/" + key);
    }

    private void Awake()
    {
        Application.targetFrameRate = 60;
        for (int i = 0; i < Count; ++i)
        {
            _idle[i,0] = LoadSprite(AssetNames[i], "Idle");
            for (int dir = 0; dir < 2; dir++)
            {
                string suffix = dir == 0 ? "Left" : "Right";
                _jump[i,dir] = LoadSprite(AssetNames[i], "Jump" + suffix);
                for (int frame = 0; frame < 3; frame++)
                    _run[i,dir,frame] = LoadSprite(AssetNames[i],"Run" + suffix + "_" + (frame + 1).ToString("00"));
                for (int frame = 0; frame < 6; frame++)
                    _skill[i,dir,frame] = LoadSprite(AssetNames[i],"Skill1" + suffix + "_" + (frame + 1).ToString("00"));
            }
        }
        SetupScene();
    }

    private static GameObject SpriteObject(string name, Sprite sprite, int order, Vector3 pos, Vector3 scale)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        go.transform.position = pos;
        go.transform.localScale = scale;
        return go;
    }

    private void SetupScene()
    {
        _camera = Camera.main;
        if (_camera == null)
        {
            var cameraObj = new GameObject("Main Camera");
            cameraObj.tag = "MainCamera";
            _camera = cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
        }
        _camera.orthographic = true;
        _camera.orthographicSize = 5.3f;
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = new Color(.19f,.31f,.45f);
        _camera.transform.position = new Vector3(9f,0f,-12f);

        Sprite backdrop = Resources.Load<Sprite>("Art/Backdrop");
        if (backdrop != null)
        {
            // Sprite is 32 x 9.6 world units before scaling; cover 36 x 11.0.
            SpriteObject("Misty Mountains",backdrop,-20, new Vector3(18f,0f,5f),new Vector3(36f/32f,11f/9.6f,1f));
        }
        Sprite ground = Resources.Load<Sprite>("Art/Ground");
        if (ground != null)
        {
            for (int i = 0; i < 10; ++i)
                SpriteObject("Ground Tile " + i,ground,-3,new Vector3(i*4f-2f,GroundY-1.125f,1),Vector3.one);
        }
        Sprite dummy = Resources.Load<Sprite>("Art/TargetDummy");
        _dummy = SpriteObject("Training Dummy",dummy,4,new Vector3(DummyX,GroundY+1.45f,0),new Vector3(.92f,.92f,1f)).GetComponent<SpriteRenderer>();
        _heroRoot = new GameObject("Player").transform;
        _heroRoot.position = new Vector3(_heroX,_heroY,0f);
        var heroObj = SpriteObject("CharacterSprite", _idle[_choice,0],6,new Vector3(_heroX,_heroY+1.07f,0f),Vector3.one*.60f);
        heroObj.transform.SetParent(_heroRoot, true);
        heroObj.transform.localPosition = new Vector3(0f,1.07f,0f);
        _hero = heroObj.GetComponent<SpriteRenderer>();
        _choice = Mathf.Clamp(PlayerPrefs.GetInt("TienLoCharacter",0),0,5);
    }

    private void Update()
    {
        float dt = Mathf.Min(Time.deltaTime,0.06f);
        for (int i=0;i<Count;i++)
        {
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) Choose(i);
        }
        if (Input.GetKeyDown(KeyCode.Tab)) Choose((_choice+1)%Count);
        if ((Input.GetKeyDown(KeyCode.K) || _attackTouch) && !_casting && _cooldown <= 0f) CastSkill();
        _attackTouch = false;
        _cooldown = Mathf.Max(0,_cooldown-dt);
        if (_damageTextTimer>0) _damageTextTimer-=dt;
        if (_dummyHp<=0)
        {
            _dummyDownTimer-=dt;
            if (_dummyDownTimer<=0)
            {
                _dummyHp=100;
                _dummy.enabled=true;
            }
        }
        int dx = 0;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || _leftTouch) dx--;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || _rightTouch) dx++;
        _moving = dx!=0;
        if (!_casting && dx!=0)
        {
            _facing = dx>0 ? 1:-1;
            _heroX=Mathf.Clamp(_heroX+dx*RunSpeed*dt,1f,33.5f);
        }
        bool grounded = _heroY <= GroundY+.002f;
        if ((Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.UpArrow)||_jumpTouch)&&grounded)
            _verticalVelocity=JumpSpeed;
        _jumpTouch=false;
        _verticalVelocity += Gravity*dt;
        _heroY=Mathf.Max(GroundY,_heroY+_verticalVelocity*dt);
        if (_heroY<=GroundY) _verticalVelocity=0;
        _heroRoot.position=new Vector3(_heroX,_heroY,0f);
        _animClock+=dt;

        int dir=_facing<0 ? 0 : 1;
        if (_casting)
        {
            _skillClock += dt;
            int frame = Mathf.Clamp(Mathf.FloorToInt(_skillClock/SkillFrameSeconds),0,5);
            _hero.sprite = _skill[_choice,dir,frame] ?? _idle[_choice,0];
            if (frame>=3 && !_hitApplied) HitTarget();
            if (_skillClock>=SkillFrameSeconds*6f)
            {
                _casting=false;
                _skillClock=0f;
            }
        }
        else if (_heroY>GroundY+.02f)
            _hero.sprite = _jump[_choice,dir] ?? _idle[_choice,0];
        else if (_moving)
            _hero.sprite = _run[_choice,dir,Mathf.FloorToInt(_animClock*10f)%3] ?? _idle[_choice,0];
        else
            _hero.sprite=_idle[_choice,0];
        if (_hero != null) _hero.color=Color.white;
        float viewWidth= _camera.orthographicSize*2f*_camera.aspect;
        float half=viewWidth/2f;
        float targetX=Mathf.Clamp(_heroX+2.2f,half,36f-half);
        Vector3 camPos=_camera.transform.position;
        _camera.transform.position=Vector3.Lerp(camPos,new Vector3(targetX,0f,-12f),dt*5f);
    }

    private void HitTarget()
    {
        _hitApplied=true;
        if (_dummyHp<=0) return;
        float distance = DummyX-_heroX;
        if (Mathf.Abs(distance)>3.2f || Mathf.Sign(distance)!=_facing) return;
        _damageText=18+_rng.Next(0,10);
        _dummyHp=Mathf.Max(0,_dummyHp-_damageText);
        _damageTextTimer=.8f;
        if (_dummyHp==0)
        {
            _dummy.enabled=false;
            _dummyDownTimer=2.0f;
        }
    }

    private void CastSkill()
    {
        _casting=true;
        _hitApplied=false;
        _skillClock=0f;
        _cooldown=.9f;
        _animClock=0f;
    }

    private void Choose(int index)
    {
        _choice=Mathf.Clamp(index,0,Count-1);
        _casting=false;
        _cooldown=0;
        _animClock=0;
        PlayerPrefs.SetInt("TienLoCharacter",_choice);
        _hero.sprite=_idle[_choice,0];
    }

    private void InitGui()
    {
        if (_panelTexture != null) return;
        _panelTexture = new Texture2D(1,1);
        _panelTexture.SetPixel(0,0,new Color(.045f,.075f,.14f,.82f));
        _panelTexture.Apply();
        _headerStyle = new GUIStyle(GUI.skin.label) {fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};
        _headerStyle.normal.textColor=Color.white;
        _smallStyle = new GUIStyle(GUI.skin.label) {fontSize=14,fontStyle=FontStyle.Bold};
        _smallStyle.normal.textColor=new Color(.91f,.94f,1f);
        _buttonStyle = new GUIStyle(GUI.skin.button) {fontSize=14,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
    }
    private void Panel(Rect r)
    {
        GUI.DrawTexture(r,_panelTexture,ScaleMode.StretchToFill);
    }
    private void OnGUI()
    {
        InitGui();
        float unit = Mathf.Clamp(Screen.width/1280f,.65f,1.2f);
        int perRow=Screen.width<770 ? 3 : 6;
        int rows=(Count+perRow-1)/perRow;
        Rect hud = new Rect(10,10,Mathf.Min(Screen.width-20,890),(50+rows*31+6)*unit);
        Panel(hud);
        GUI.Label(new Rect(20,12,hud.width-10,32*unit),"TIEN LO KY DUYEN 2D  |  UNITY 6000.6.11f1 TEST",_headerStyle);
        float buttonWidth=Mathf.Min(139*unit,(hud.width-16f)/perRow-4f);
        for(int i=0;i<Count;i++)
        {
            int col=i%perRow;
            int row=i/perRow;
            float xx=17f+col*(buttonWidth+4f);
            float yy=50f*unit+row*(30f*unit);
            Color old=GUI.backgroundColor;
            GUI.backgroundColor = i==_choice ? Colors[i] : new Color(.61f,.67f,.8f);
            if(GUI.Button(new Rect(xx,yy,buttonWidth,27*unit),Names[i],_buttonStyle))Choose(i);
            GUI.backgroundColor=old;
        }
        Rect bottom=new Rect(10,Screen.height-(102*unit+10),Mathf.Min(Screen.width-20,810),90*unit);
        Panel(bottom);
        GUI.Label(new Rect(bottom.x+9,bottom.y+9,bottom.width-14,26*unit),
            "A / D: CHAY    SPACE: NHAY    K: CHIEU 1    1-6: CHON NHAN VAT",_smallStyle);
        GUI.Label(new Rect(bottom.x+9,bottom.y+36*unit,bottom.width-14,24*unit),
            _casting ? "CHIEU 1 - frame "+ (Mathf.Clamp(Mathf.FloorToInt(_skillClock/SkillFrameSeconds)+1,1,6)) + "/6" :
             "Nhan vat: " + Names[_choice] + "     Target HP: " + _dummyHp + "/100",_smallStyle);

        if(_camera !=null && _dummyHp>0)
        {
            Vector3 pos=_camera.WorldToScreenPoint(new Vector3(DummyX,GroundY+3.3f,0f));
            float x=pos.x-70;
            float y=Screen.height-pos.y;
            GUI.DrawTexture(new Rect(x,y,140,12),Texture2D.grayTexture);
            Color old=GUI.color;
            GUI.color=new Color(.9f,.25f,.25f);
            GUI.DrawTexture(new Rect(x,y,140*_dummyHp/100f,12),Texture2D.whiteTexture);
            GUI.color=old;
            if(_damageTextTimer>0)
                GUI.Label(new Rect(x+25,y-35,125,30),"-"+_damageText,_headerStyle);
        }
        // Dedicated touch buttons; also usable with a mouse.
        float y2=Screen.height-100*unit;
        float b=72*unit;
        _leftTouch=GUI.RepeatButton(new Rect(Screen.width-4*b-52*unit,y2,b,b),"<",_buttonStyle);
        _rightTouch=GUI.RepeatButton(new Rect(Screen.width-3*b-42*unit,y2,b,b),">",_buttonStyle);
        if(GUI.Button(new Rect(Screen.width-2*b-23*unit,y2,b,b),"NHAY",_buttonStyle))_jumpTouch=true;
        if(GUI.Button(new Rect(Screen.width-b-12*unit,y2,b,b),"K",_buttonStyle))_attackTouch=true;
    }

    private void OnDestroy()
    {
        if(_panelTexture!=null)Destroy(_panelTexture);
    }
}
