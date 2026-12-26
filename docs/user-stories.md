# User Stories — EduHub

## Sinh viên

### US-01 · Tham gia một CLB
Là sinh viên, tôi muốn tham gia một CLB, để cùng sinh hoạt với các bạn cùng sở thích.
- Tiêu chí 1: Given chưa là thành viên của CLB, When tham gia CLB, Then sinh viên được thêm vào `club.Members` và `club.MemberCount()` tăng thêm 1.
- Tiêu chí 2: Given đã là thành viên của CLB, When tham gia lại, Then hệ thống từ chối và không tạo bản ghi trùng.

### US-02 · Đăng ký một sự kiện
Là sinh viên, tôi muốn đăng ký một sự kiện, để giữ chỗ tham dự.
- Tiêu chí 1: Given sự kiện vẫn còn chỗ (`HasCapacity` trả về `true`), When đăng ký, Then tạo `Registration` ở trạng thái `Pending`.
- Tiêu chí 2: Given sự kiện đã hết chỗ (đạt `Capacity`), When đăng ký, Then hệ thống từ chối và thông báo hết chỗ.

### US-03 · Check-in tại sự kiện
Là sinh viên, tôi muốn check-in khi đến sự kiện, để được ghi nhận có mặt.
- Tiêu chí 1: Given phiếu đăng ký đang ở trạng thái `Confirmed`, When thực hiện check-in bằng hình thức hợp lệ (`QrCode` hoặc `Manual`), Then tạo `CheckIn` gắn với phiếu đăng ký đó.
- Tiêu chí 2: Given phiếu đăng ký đang ở trạng thái `Pending` hoặc `Cancelled`, When thực hiện check-in, Then hệ thống từ chối và báo lỗi nghiệp vụ.

## Ban CLB

### US-04 · Tạo sự kiện
Là Ban CLB, tôi muốn tạo sự kiện cho câu lạc bộ, để thu hút thành viên tham gia.
- Tiêu chí 1: Given có `ClubId` hợp lệ, tiêu đề không trống và `Capacity > 0`, When tạo sự kiện, Then sự kiện mới được khởi tạo gắn đúng `ClubId`.
- Tiêu chí 2: Given tiêu đề trống hoặc `Capacity <= 0`, When tạo sự kiện, Then hệ thống báo lỗi dữ liệu đầu vào không hợp lệ.

### US-05 · Xem báo cáo tham dự
Là Ban CLB, tôi muốn xem báo cáo tham dự của sự kiện, để đánh giá hiệu quả tổ chức.
- Tiêu chí 1: Given sự kiện đã có người đăng ký và check-in, When xem báo cáo tham dự, Then hiển thị đúng số người đăng ký trên sức chứa (`registered/Capacity`) và tổng số người đã check-in.
- Tiêu chí 2: Given sự kiện có danh sách phiếu đăng ký, When xem báo cáo tham dự, Then liệt kê rõ từng thành viên ở trạng thái đã check-in hoặc chưa check-in.

## Admin

### US-06 · Ngừng hoạt động một thành viên
Là Admin, tôi muốn ngừng hoạt động một thành viên, để giữ danh sách thành viên CLB chính xác.
- Tiêu chí 1: Given thành viên đang ở trạng thái `Active`, When Admin gọi ngừng hoạt động (`Deactivate`), Then `IsActive()` trả về `false`.
- Tiêu chí 2: Given thành viên đã bị ngừng hoạt động, When tra cứu dữ liệu sự kiện cũ, Then lịch sử đăng ký của thành viên đó vẫn được giữ nguyên.
