# TIÊN LỘ KỲ DUYÊN 2D — UNITY 6000.6.11f1

## Đây là gì?
Dự án **Unity C#** thử nghiệm mới dành cho **Unity Editor 6000.6.11f1**, không phải HTML/EXE/APK.
Gồm **6 nhân vật chibi** (3 nam, 3 nữ), sprite đứng yên, chạy trái/phải, nhảy, 6 khung **Chiêu thức 1** cho mỗi hướng, bản đồ thử nghiệm và hình nộm.

## Mở và chạy
1. Cài Unity Hub và Unity Editor **6000.6.11f1**.
2. Giải nén ZIP, chỉ định Unity Hub → Add project from disk → thư mục chứa `Assets`, `Packages`, `ProjectSettings`.
3. Mở `Assets/Scenes/TienLo_Test.unity` nếu Unity chưa mở scene.
4. Nhấn **Play**. Lần đầu Unity sẽ import các PNG và tạo thư mục Library.

## Điều khiển
- `A / D` hoặc `← / →`: chạy.
- `Space` / `W` / `↑`: nhảy.
- `K`: Chiêu thức 1 (6 khung).
- `1`–`6`: đổi nhân vật.
- Có các nút cảm ứng ở góc phải màn hình để thử bằng chuột/chạm.

## Tổ chức
- `Assets/Scripts/TienLoTestGame.cs`: mã điều khiển, chuyển động, chiến đấu và giao diện.
- `Assets/Resources/Characters/<Nhân vật>/`: mỗi sprite PNG riêng 512×512, nền RGBA trong suốt, căn giữa.
- `Assets/Resources/Art/`: ảnh nền và hình nộm thử nghiệm.
- `Assets/Scenes/TienLo_Test.unity`: scene khởi đầu.
- `ProjectSettings/ProjectVersion.txt`: chỉ định phiên bản **6000.6.11f1**.

## Phạm vi và giới hạn
- Đây là **prototype Unity mới** chuyển từ tài nguyên đã lưu; không phải bản port đầy đủ hệ thống nhiệm vụ, tu luyện hay bản đồ của game HTML.
- Khung chạy thứ ba được biến đổi nhẹ từ tư thế chạy hiện có, không phải một khung vẽ tay mới.
- Khung Chiêu thức 1 được tạo bằng các **sheet kỹ năng 6 tư thế mới**, không dùng file kỹ năng cũ; nhưng rìa hiệu ứng hoặc khoảng cách nhân vật có thể cần chỉnh thêm khi chạy trong Unity.
- **Chưa kiểm thử biên dịch hoặc chạy trực tiếp trong Unity Editor**, vì môi trường tạo file hiện tại không có Unity. Đã kiểm tra cấu trúc dự án, tham chiếu nguồn và ảnh PNG bằng chương trình.
- Chỉ là **bản thử nghiệm để duyệt**; game HTML chính **không bị thay thế**.

## Khi gặp lỗi
- Chọn **Unity 6000.6.11f1** trong Unity Hub.
- Chờ nhập tài nguyên xong; mở đúng scene.
- Nếu có lỗi C# trong Console, gửi ảnh/nhật ký lỗi để sửa.
- Không tải thêm package từ Asset Store; tất cả ảnh dùng trong bản thử nghiệm đã đóng gói.
