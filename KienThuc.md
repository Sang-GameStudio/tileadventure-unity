Chào Sang! Rất vui khi thấy bạn bắt đầu bước vào giai đoạn "mổ xẻ" mã nguồn toàn bộ project. Đây là cách tiếp cận cực kỳ chuẩn xác của một lập trình viên chuyên nghiệp: **Hiểu sâu sắc các viên gạch nền tảng C# trước khi đi vào giải phẫu kiến trúc.**

Dưới đây là phần giải thích toàn bộ các mục kiến thức nền tảng C# mà bạn yêu cầu, đi theo cấu trúc: **Định nghĩa đơn giản $\rightarrow$ Tại sao cần dùng $\rightarrow$ Ví dụ đời sống $\rightarrow$ Minh họa code thực tế trong dự án Tile Adventure của bạn.**

---

## 1. Cú pháp C# cơ bản: `class`, `struct`, `interface`, `property`, `enum`

### A. `class` vs `struct` (Reference Type vs Value Type)

* **Nó là gì?**
* **Class (Reference Type - Kiểu tham chiếu):** Giống như một bản thiết kế. Khi tạo một đối tượng từ Class, biến đó không trực tiếp chứa dữ liệu mà chỉ chứa **địa chỉ ô nhớ** trỏ đến dữ liệu đó trên vùng nhớ **Heap**.
* **Struct (Value Type - Kiểu giá trị):** Là một khối dữ liệu nhỏ tự chứa chính giá trị đó trên vùng nhớ **Stack**.


* **Tại sao cần dùng?**
* Dùng **Class** cho các đối tượng lớn, có vòng đời phức tạp, có tính thừa kế (như `GamePresenter`, `TileView`).
* Dùng **Struct** cho các gói dữ liệu siêu nhỏ, nhẹ, cần khởi tạo/xóa liên tục mà không gây "rác" cho bộ nhớ (Garbage Collection - GC), giúp game không bị giật lag.


* **Ví dụ đời sống:**
* **Class:** Giống như **Sổ sổ đỏ ngôi nhà**. Bạn trao cho ai tấm giấy (tham chiếu), họ tìm đến đúng địa chỉ đó để sửa nhà. Nhiều người giữ photocopy sổ đỏ thì vẫn là chung một ngôi nhà.
* **Struct:** Giống như **Tờ tiền 100k**. Bạn đưa cho ai tờ tiền 100k (coppy giá trị), họ tiêu xài gì thì tiền trong ví của bạn vẫn giữ nguyên không bị ảnh hưởng.


* **Áp dụng trong dự án:**
* `GamePresenter`, `GameModel`, `TileView` là **Class**.
* `Vector3`, `Color`, hoặc struct gói dữ liệu vị trí `TilePosition` là **Struct**.



---

### B. `interface` (Bản hợp đồng giao tiếp)

* **Nó là gì?** Là một lớp vỏ chỉ chứa lời khai báo tên hàm/thuộc tính chứ **không chứa phần thân code xử lý bên trong**.
* **Tại sao cần dùng?** Để tạo sự liên kết lỏng lẻo (Loosely Coupled). Lớp gọi Interface chỉ cần biết "anh có thể làm được việc này", chứ không quan tâm "anh làm việc đó bằng cách nào".
* **Ví dụ đời sống:** **Ổ cắm điện 2 chấu**. Ổ cắm hứa cấp điện 220V. Bạn cắm Quạt, Tivi hay Sạc điện thoại vào cũng được, ổ cắm không thèm quan tâm bên trong Tivi hoạt động ra sao.
* **Áp dụng trong dự án:** `IGameView` chính là Interface. `GamePresenter` chỉ giao tiếp với `IGameView`, giúp Presenter hoàn toàn độc lập với giao diện Unity.

---

### C. `property` (Thuộc tính đóng gói dữ liệu)

* **Nó là gì?** Là cơ chế bảo vệ biến bằng các từ khóa `get` (đọc) và `set` (ghi).
* **Tại sao cần dùng?** Tránh việc các script bên ngoài tự ý nhảy vào sửa đổi dữ liệu lung tung làm hỏng game (Nguyên lý Đóng gói - Encapsulation).
* **Ví dụ đời sống:** **Băng chuyền tính tiền ở siêu thị**. Bạn chỉ được phép nhìn xem giá tiền hiển thị (`get`), chứ không được tự tay móc bút ra sửa lại số tiền trên màn hình máy tính tiền (`set` bị khóa).
* **Áp dụng trong dự án:**
```csharp
public int Layer { get; private set; } // Bên ngoài chỉ được ĐỌC (get), chỉ chính TileView mới được SỬA (set)

```



---

### D. `enum` (Tập hợp các hằng số định danh)

* **Nó là gì?** Là kiểu dữ liệu đếm danh sách các trạng thái bằng từ ngữ dễ đọc thay vì dùng các con số khô khan (`0, 1, 2`).
* **Tại sao cần dùng?** Giúp code rõ ràng, tránh nhầm lẫn. Code viết `GameState.Playing` sẽ dễ hiểu hơn rất nhiều so với viết `if (state == 1)`.
* **Ví dụ đời sống:** **Đèn giao thông**. Chỉ có 3 trạng thái cố định: `Red`, `Yellow`, `Green`.
* **Áp dụng trong dự án:** Định nghĩa trạng thái game (`GameState.Home`, `GameState.Playing`, `GameState.Win`, `GameState.Lose`).

---

## 2. Interface (`IGameView`, `IPointerClickHandler`...) trong MVP

Project của bạn ứng dụng Interface ở 2 cấp độ cực kỳ đẳng cấp:

### A. `IGameView` (Tách rời Logic & Render trong MVP)

* **Bản chất:** `GamePresenter` (nơi tính toán) **không hề biết** `GameView` (nơi vẽ UI) trông như thế nào. Presenter chỉ nắm giữ một biến kiểu `IGameView`.
* **Cách hoạt động:** Khi Presenter tính toán xong gạch match 3, nó gọi: `_view.PlaySound("match");` hoặc `_view.ShowWin();`.
* **Lợi ích phỏng vấn:** Nếu sếp bảo bạn chuyển toàn bộ UI từ 2D sang UI Toolkit hoặc 3D, bạn **chỉ cần viết lại class View mới** tuân thủ `IGameView`, toàn bộ code logic của `GamePresenter` và `GameModel` giữ nguyên $100\%$, không hỏng 1 dòng code!

### B. `IPointerClickHandler` (Bắt sự kiện Click chuẩn Unity EventSystem)

* **Bản chất:** Thay vì dùng hàm `OnMouseDown()` cũ kỹ của Unity (vốn tốn tài nguyên và hay lỗi trên Mobile), `TileView` kế thừa `IPointerClickHandler`.
* **Cách hoạt động:** Unity EventSystem sẽ tự động lắng nghe ngón tay/chuột chạm vào gạch và kích hoạt hàm:
```csharp
public void OnPointerClick(PointerEventData eventData)
{
    if (IsExposed) OnTileClicked?.Invoke(this);
}

```



---

## 3. Generic & Collection (`List`, `Dictionary`, Array/Matrix)

Trong game Match-3 / Tile, Collection là trái tim dùng để quản lý ma trận gạch:

### A. `List<T>` (Danh sách động)

* **Đặc điểm:** Độ dài co dãn linh hoạt. Thêm (`Add`), Xóa (`Remove`) phần tử cực dễ.
* **Áp dụng:** Khay chứa gạch (`List<TileView> _activeTilesInRack`) hoặc danh sách gạch trên bàn chơi. Khi nhét gạch vào khay, dùng `_tilesInRack.Add(tile)`; khi match 3 nổ gạch, dùng `_tilesInRack.Remove(tile)`.

### B. `Dictionary<TKey, TValue>` (Bảng tra cứu Mã Key $\rightarrow$ Giá trị)

* **Đặc điểm:** Lưu trữ theo cặp **Chìa khóa (Key)** và **Giá trị (Value)**. Tốc độ tìm kiếm siêu tốc $O(1)$.
* **Ví dụ đời sống:** **Móc treo chìa khóa ở khách sạn**. Móc số `101` (Key) treo chìa khóa phòng `101` (Value).
* **Áp dụng trong dự án:** Quản lý kho Sprite theo ID (`Dictionary<int, Sprite>`), bấm ID = `1` lấy ngay ra hình quả Dứa 🍍 mà không cần chạy vòng lặp tìm kiếm.

### C. Array 2D / Ma trận (`TileView[,]`)

* **Đặc điểm:** Cố định số hàng, số cột (`[row, col]`).
* **Áp dụng:** Quản lý tọa độ không gian gạch trên bàn chơi để kiểm tra hàng xóm xung quanh, tính toán tọa độ đè gạch (Layer).

---

## 4. Delegate, Event, `Action` / `Func` – Luồng giao tiếp giữa các Layer

Đây là kiến trúc **Observer Pattern (Người phát - Người nghe)** giúp các tầng code nói chuyện với nhau mà không dính chặt vào nhau.

### A. `Action` (Delegate không trả về giá trị)

* **Nó là gì?** Là một "chiếc loa phát thanh". Class này bắn tín hiệu, Class khác đăng ký lắng nghe.
* **Luồng chạy thực tế trong Tile Adventure:**
1. **Model** có một loa phát thanh: `public Action<int> OnMatchFound;`
2. **Presenter** đăng ký ghé tai nghe: `_model.OnMatchFound += HandleMatchFound;`
3. Khi Model tính đủ 3 quả trùng ID: `OnMatchFound?.Invoke(tileId);`
4. Ngay lập tức, hàm `HandleMatchFound` ở Presenter tự động nhảy vào xử lý nổ gạch!



### B. `Func` (Delegate CÓ trả về giá trị)

* Tương tự Action nhưng dòng cuối cùng bắt buộc phải trả về một giá trị (VD: `Func<int, bool>` truyền vào `int`, trả về `bool`).

---

## 5. `async/await` & `Task` – Lập trình Bất đồng bộ tuần tự

Đây là vũ khí hạng nặng giúp game của bạn chạy animation mượt mà mà **không bị đơ khung hình (Freeze)**.

### A. Tại sao không dùng `Coroutine` cũ?

`Coroutine` viết rất cồng kềnh, khó trả về kết quả, và không thể bọc trong khối `try/catch` để bắt lỗi chuẩn C#. `async/await` là chuẩn C# hiện đại hơn rất nhiều.

### B. Luồng hoạt động trong Tile Adventure

Hãy nhìn đoạn code gạch bay từ bàn chơi xuống khay chứa:

```csharp
public async Task MoveToAsync(Vector3 targetPosition, float duration)
{
    // Chờ DOTween bay mượt về khay slot mới chạy tiếp code phía sau
    await transform.DOMove(targetPosition, duration)
        .SetEase(Ease.OutQuad)
        .AsyncWaitForCompletion();
}

```

* **`async`**: Báo cho C# biết hàm này là hàm đa nhiệm chạy xuyên thời gian.
* **`await`**: Nhả quyền điều khiển cho Unity vẽ khung hình (Frame), tạm dừng luồng code tại đây cho đến khi viên gạch bay **đúng 0.5s đến nơi an toàn**, code bên dưới mới bắt đầu chạy tiếp!
* **Kết quả:** Code viết từ trên xuống dưới đọc mượt như văn xuôi, không bị dính tình trạng gạch chưa bay tới nơi mà dữ liệu đã nổ mất tiêu.

---

## 6. LINQ cơ bản (Language Integrated Query)

LINQ là tập hợp các hàm xử lý/tìm kiếm dữ liệu trong `List` hoặc `Array` siêu ngắn gọn chỉ bằng 1 dòng code.

### Các hàm LINQ kinh điển trong dự án của bạn:

1. **`Where` (Lọc danh sách):**
```csharp
// Tìm tất cả các viên gạch có ID là quả Dứa (ID = 1)
var pineappleTiles = _activeTilesInRack.Where(t => t.TileId == 1).ToList();

```


2. **`Count` (Đếm số lượng thỏa điều kiện):**
```csharp
// Kiểm tra xem trong khay có đủ 3 quả Dứa chưa
int count = _tilesInRack.Count(t => t == tileId);
if (count >= 3) { /* Match 3! */ }

```


3. **`FirstOrDefault` (Lấy phần tử đầu tiên thỏa điều kiện):**
```csharp
// Tìm ô gạch trống đầu tiên trên khay
var emptySlot = _rackSlots.FirstOrDefault(slot => slot.IsEmpty);

```



---

### 💡 Tóm tắt dành cho bạn:

Bây giờ bạn đã nắm trọn tấm bản đồ kiến thức C# nền tảng của project:

1. **MVP** tách bằng **Interface** (`IGameView`).
2. **Dữ liệu** truyền ngược lại bằng **Action / Event**.
3. **Khay chứa** quản lý bằng **List & LINQ**.
4. **Hoạt ảnh bay / nổ gạch** chạy tuần tự bằng **async/await Task**.

Bạn đọc qua các mục này thấy phần nào cần mình lấy thêm ví dụ hoặc giảng sâu hơn nữa không? Nếu đã thông suốt, bạn cứ bảo **"Tiếp tục"** để tụi mình bước sang mục kiến thức chuyên sâu tiếp theo nhé!