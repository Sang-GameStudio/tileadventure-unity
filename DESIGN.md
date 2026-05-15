# ARCHITECTURE DESIGN DOCUMENT - TILE ADVENTURE

Link GitHub: https://github.com/Sang-GameStudio/tileadventure-unity

Tài liệu này trình bày chi tiết các quyết định về kiến trúc, cấu trúc dữ liệu, giải pháp thuật toán và những đánh đổi kỹ thuật được áp dụng trong dự án game **Tile Adventure** (Game xếp gạch bộ ba chủ đề trái cây nhiệt đới).

---

## 1. Các Quyết Định Về Kiến Trúc (Architectural Decisions)

Hệ thống mã nguồn của dự án được xây dựng dựa trên ba nguyên lý cốt lõi: tách biệt thành phần xử lý (Separation of Concerns), lập trình bất đồng bộ tối ưu hóa hiệu năng, và quản lý tài nguyên linh hoạt.

### 1.1 Mô Hình Kiến Trúc MVP (Model - View - Presenter)
Để tránh hiện tượng "Fat MonoBehaviour" (Mã nguồn bị phình to và phụ thuộc chặt chẽ vào vòng đời của Unity), dự án áp dụng mô hình kiến trúc **MVP** tách biệt giao diện và logic:
* **Model (`GameModel`)**: Chịu trách nhiệm lưu trữ dữ liệu trạng thái thuần túy của trò chơi (danh sách ID gạch hiện có trên khay chứa, số lượng bộ ba mục tiêu cần đạt). Thành phần này hoàn toàn độc lập, không kế thừa từ `MonoBehaviour`.
* **View (`GameView`, `TileView`, `IGameView`)**: Chỉ đảm nhận nhiệm vụ hiển thị đồ họa, bắt sự kiện tương tác của người dùng từ hệ thống `EventSystems` (`IPointerClickHandler`), phát âm thanh hiệu ứng và thực thi các chuyển động trực quan thông qua thư viện DOTween.
* **Presenter (`GamePresenter`)**: Bộ điều phối trung tâm nắm giữ logic vận hành trò chơi. Presenter lắng nghe các sự kiện tương tác từ View, ra lệnh cập nhật trạng thái bên trong Model, kiểm tra điều kiện Thắng/Thua, và điều khiển View cập nhật lại giao diện hiển thị tương ứng. Các thành phần giao tiếp thông qua Interface (`IGameView`), tăng tính linh hoạt và dễ dàng viết Unit Test độc lập.

### 1.2 Hệ Thống Điều Khiển Bất Đồng Bộ (Async/Await Task System)
Thay vì lạm dụng vòng lặp `Coroutine` truyền thống của Unity vốn dễ gây khó khăn trong việc quản lý luồng dữ liệu trả về, hệ thống xử lý logic trong game phối hợp chặt chẽ giữa `async/await C# Tasks` và DOTween (`AsyncWaitForCompletion()`):
* Quản lý tuần tự các hoạt động chuyển động có độ trễ: Viên gạch di chuyển mượt mà bay lên khay chứa (`MoveToAsync`), tạm dừng luồng để người chơi kịp quan sát đủ bộ 3, chạy animation thu nhỏ biến mất (`PlayMatchAnimationAsync`), rồi mới tiến hành giải phóng bộ nhớ và dồn chỗ các ô gạch còn lại.
* Ngăn chặn triệt để hiện tượng tranh chấp vị trí (Race Condition) khi người chơi click chuột quá nhanh bằng hệ thống khóa logic khóa trạng thái (`_isProcessingMatch`, `_isInserting`).

### 1.3 Quản Lý Tài Nguyên Bằng Unity Addressables
Thay vì sử dụng cơ chế gán cứng Prefab vào Scene hoặc nạp tài nguyên đồng bộ bằng `Resources.Load` dễ gây hao tổn bộ nhớ RAM và kéo dài thời gian khởi động game, dự án tích hợp hệ thống **Unity Addressables**:
* Prefab của ô gạch (`TilePrefab`) được đóng gói riêng biệt dưới dạng Packed Asset và được sinh ra động một cách bất đồng bộ (`Addressables.InstantiateAsync`).
* Giải pháp này giúp tối ưu dung lượng phân bổ tài nguyên, sẵn sàng cho việc mở rộng quy mô dự án hoặc tải map từ bộ nhớ ngoài một cách dễ dàng.

### 1.4 Tối Ưu Hóa Bộ Đệm Đồ Họa Cục Bộ
Để khắc phục triệt để hiện tượng xung đột luồng và đóng băng bộ đệm hiển thị (Presentation Stall) đặc trưng của Unity 6 trên môi trường Standalone Build độc lập, dự án thiết lập cấu hình khóa cứng tốc độ khung hình tiêu chuẩn (`Application.targetFrameRate = 60`) tại hàm khởi tạo `Awake` và ép buộc hệ thống sử dụng API đồ họa **Direct3D11** quốc dân thay vì DirectX 12. Điều này đảm bảo tính ổn định tuyệt đối về mặt đồ họa xuyên suốt quá trình chuyển cảnh và nạp map.

---

## 2. Cách Cấu Trúc Dữ Liệu Màn Chơi (Level Data Structuring)

Hệ thống quản lý màn chơi được mô-đun hóa cao thông qua việc sử dụng bộ đôi công cụ lưu trữ dữ liệu cấu hình độc lập `ScriptableObject`.

### 2.1 Cấu trúc Lưu Trữ `LevelData` và `TileConfig`
* **`TileConfig`**: ScriptableObject đóng vai trò là một cơ sở dữ liệu đồ họa tập trung. Nó lưu trữ danh sách tập hợp 14 Icon Sprites trái cây nhiệt đới và Sprite nền của ô gạch (`tileBase`), giúp việc thay đổi theme hoặc thêm asset mỹ thuật mới được thực hiện chỉ trong một click mà không cần can thiệp vào code.
* **`LevelData`**: ScriptableObject đại diện cấu hình cho từng màn chơi riêng biệt (từ Level 1 đến Level 10). Đối tượng này chứa:
    * `levelNumber`: Chỉ số định danh màn chơi.
    * `targetTriples`: Số lượng bộ ba cần triệt tiêu tối thiểu để giành chiến thắng.
    * `tilePositions`: Một mảng danh sách các cấu trúc dữ liệu tùy biến `TilePosition`.

### 2.2 Định Nghĩa Ma Trận Vị Trí và Lớp Logic (`TilePosition`)
Mỗi ô gạch trên bàn chơi được định nghĩa bởi một lớp dữ liệu có cấu trúc bao gồm:
* `Vector3 position`: Tọa độ không gian 2D cụ thể (X, Y) và chiều sâu Z đại diện cho thứ tự lớp hiển thị.
* `int layer`: Chỉ số phân tầng logic phục vụ cho thuật toán đè gạch (Lớp 0 nằm dưới cùng, các lớp cao hơn 1, 2, 3... xếp chồng lên trên).

### 2.3 Thuật Toán Quét Trạng Thái Chồng Lấn (Layering & Overlapping Detection)
Khi màn chơi được nạp, hoặc sau mỗi cú click chuột làm biến động số lượng gạch trên bàn, hệ thống `LevelLoader` sẽ kích hoạt hàm `UpdateAllTilesExposedStatus` để tính toán lại xem ô gạch nào có thể click (`IsExposed = true`) và ô nào bị khóa:
1.  Hệ thống thực hiện quét cặp (Double Loop) so sánh giữa tất cả các ô gạch hiện diện trên bàn chơi.
2.  Nếu một ô gạch B có chỉ số phân tầng logic cao hơn ô gạch A (`tileB.Layer > tileA.Layer`), hệ thống sẽ tính toán va chạm hình học không gian vùng lõi hộp bao `Collider2D.bounds` của chúng.
3.  Để tối ưu hóa trải nghiệm người dùng (UX) tránh việc gạch chỉ cần chạm nhẹ ở góc cạnh cũng bị khóa oan, thuật toán sử dụng một hệ số thu hẹp vùng va chạm thực tế xuống còn 80% (`factor = 0.8f`).
4.  Nếu vùng va chạm thu hẹp của hai gạch chồng lấn nhau (`rectA.Overlaps(rectB)`), ô gạch nằm dưới (A) sẽ lập tức bị khóa tương tác, tự động đổi màu sang trạng thái mờ xám (`_blockedColor`). Thứ tự hiển thị đồ họa cũng được gán tự động (`sortingOrder = _layer * 10`) để đảm bảo tính nhất quán giữa thị giác và logic.

---

## 3. Cách Đảm Bảo Tính Giải Được Của Màn Chơi (Solvability Guarantee)

Một trong những thử thách lớn nhất của dòng game Match-3 Tile là việc sinh ngẫu nhiên các loại quả có thể dẫn tới việc người chơi bị kẹt (bế tắc) do màn chơi thiếu mất các quân cờ tương ứng để hoàn thành bộ ba. Dự án giải quyết triệt để vấn đề này bằng một **Thuật toán Sinh Bộ Ba Đảm Bảo Giải Được (Automated Triplet Generation Algorithm)** tích hợp trong hàm `GenerateSolvableIconIds` tại `LevelLoader.cs`.

### Quy trình 4 bước vận hành của thuật toán:
1.  **Đếm tổng số vị trí gạch**: Khi nhà thiết kế màn chơi sắp đặt bố cục map trong `LevelData`, thuật toán sẽ lấy ra tổng số lượng gạch (`totalTiles`). Quy chuẩn thiết kế bắt buộc tổng số lượng gạch trên map phải là một số chia hết cho 3. Từ đó, tính ra chính xác số lượng bộ ba hoàn chỉnh cần phải sinh ra: `numTriples = totalTiles / 3`.
2.  **Xáo trộn danh sách Icon gốc (Fisher-Yates Shuffle)**: Hệ thống lấy ra danh sách 14 ID loại quả có sẵn trong `TileConfig`, thực hiện xáo trộn ngẫu nhiên danh sách gốc này để đảm bảo mỗi lần nạp lại màn chơi, danh sách các loại quả chủ đạo xuất hiện sẽ hoàn toàn khác nhau, tạo sự tươi mới cho trò chơi.
3.  **Nhân bản tạo bộ ba tuyệt đối**: Thuật toán thực hiện vòng lặp lấy ra lần lượt từng ID trái cây trong danh sách đã xáo trộn, thực hiện **nhân bản chính xác 3 lần** quân cờ đó và đẩy vào mảng ID tổng thể. Quá trình này cam kết tổng số lượng của từng loại quả xuất hiện trên bàn chơi luôn luôn là một bội số của 3 (ví dụ: luôn có đúng 3 quả táo, 6 quả dâu, 9 quả chuối...). Không bao giờ có quân cờ rác hoặc quân cờ bị lẻ loi đơn độc.
4.  **Xáo trộn danh sách ID tổng thể**: Trước khi gán các ID này vào danh sách tọa độ vật lý, mảng ID tổng thể sẽ được xáo trộn ngẫu nhiên một lần cuối cùng. Điều này nhằm phân tán vị trí các quân cờ giống nhau ra khắp các tầng và tọa độ khác nhau trên map, ngăn chặn việc 3 quân cờ giống nhau nằm quá gần nhau gây mất tính thách thức của trò chơi, đồng thời giữ vững cam kết màn chơi luôn có lời giải đáp án cuối cùng.

---

## 4. Các Sự Đánh Đổi Hoặc Các Phần Muốn Cải Thiện (Trade-offs & Future Improvements)

### 4.1 Các sự đánh đổi kỹ thuật trong dự án (Trade-offs)
* **Nạp Asset tuần tự bằng Vòng lặp `for` có `await`**: Trong `LevelLoader.cs`, các ô gạch được nạp tuần tự từ ổ cứng thông qua việc `await handle.Task` trong vòng lặp. Sự đánh đổi này giúp mã nguồn cực kỳ dễ kiểm soát lỗi hiển thị, đảm bảo tính tuần tự chính xác khi tính toán thứ tự hiển thị layer đồ họa. Tuy nhiên, đổi lại nó làm tăng nhẹ thời gian nạp map (gây ra hiện tượng khựng nhẹ mili-giây nếu số lượng gạch lên tới hàng trăm ô).
* **Chuyển cảnh trực tiếp không qua LoadingScene trung gian cho các nút điều hướng nhanh**: Việc cho phép nút Reset hoặc nút Next Level nạp trực tiếp lại cảnh `"Gameplay"` giúp tinh giản bớt số lượng Scene cần quản lý trong code điều hướng. Tuy nhiên, điều này tạo áp lực dọn dẹp bộ nhớ đệm đồ họa tức thời cho GPU trên file Build Standalone, buộc hệ thống phải can thiệp bằng các biện pháp khóa cứng FPS và hạ cấp API đồ họa về DX11 để đảm bảo an toàn.

### 4.2 Các phần muốn cải thiện nếu có thêm thời gian (Future Improvements)
* **Tích hợp Cơ chế Object Pooling cho các Tile**: Thay vì liên tục gọi lệnh khởi tạo tài nguyên `Addressables.InstantiateAsync` và hủy đối tượng `Destroy(gameObject)` mỗi khi nạp lại màn chơi hoặc khi người chơi khớp thành công bộ ba, việc xây dựng một bộ kho chứa tái sử dụng (Object Pool) cho các TileView sẽ giúp triệt tiêu hoàn toàn việc phân bổ bộ nhớ rác (Garbage Collection), tối ưu hóa hiệu năng CPU vượt trội.
* **Xây dựng Công Cụ Thiết Kế Màn Chơi Tùy Biến (Custom Level Editor Window)**: Hiện tại dữ liệu tọa độ và phân tầng gạch trong ScriptableObject phải nhập thủ công. Việc phát triển thêm một công cụ giao diện đồ họa mở mở rộng trong Editor (Sử dụng `UnityEditor` và `GUILayout`) cho phép kéo thả, phân lớp gạch trực quan bằng chuột sẽ giúp tăng tốc độ sản xuất nội dung màn chơi lên gấp hàng chục lần.
* **Thuật toán Kiểm Tra Độc Lập Trạng Thái Bế Tắc (Graph-based Solvability Deadlock Checker)**: Mặc dù thuật toán hiện tại đảm bảo tổng số lượng gạch chia hết cho 3, nhưng vẫn có tỷ lệ nhỏ các quân cờ khớp nhau bị giấu quá sâu dưới các lớp gạch khác nhau, dẫn tới việc khay chứa 7 ô bị đầy trước khi người chơi kịp đào được quân cờ thứ ba ở đáy. Việc phát triển một thuật toán duyệt đồ thị (Graph-Traversal) chạy ngầm giả lập AI chơi thử để kiểm tra cấu trúc đè gạch trước khi xuất bản map sẽ đảm bảo trải nghiệm UX đạt mức độ hoàn hảo tối đa.