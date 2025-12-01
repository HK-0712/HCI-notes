# 15. HTML5 新增表單元素與屬性 (New Form Elements and Attributes)

HTML5 引入了新的表單元素和屬性，以增強表單的功能和使用者體驗。

## 5. 新增表單元素 (New Form Elements)

**注意：** 並非所有主流瀏覽器都支援所有新的表單元素。如果它們不受支援，它們將表現為常規的文字欄位。

### `<datalist>` 元素

*   **用途：** 為 `<input>` 元素指定一組預定義的選項列表。
*   **功能：** 提供「**自動完成**」功能。當使用者輸入資料時，會看到一個預定義選項的下拉列表。
*   **綁定：** 使用 `<input>` 元素的 `list` 屬性將其與 `<datalist>` 元素綁定。

### `<keygen>` 元素 (已棄用)

*   **用途：** 在表單中指定一個**密鑰對生成器**欄位，提供一種安全的方式來驗證使用者。
*   **工作原理：** 當表單提交時，會生成一對密鑰：
    *   **私鑰 (Private Key)：** 儲存在本地。
    *   **公鑰 (Public Key)：** 發送到伺服器。公鑰可用於生成客戶端證書，以便將來驗證使用者。

```html
<form action="demo_keygen.asp" method="get">
    User: <input type="text" name="usr" />
    Encryption: <keygen name="security" />
    <input type="submit" />
</form>
```

### `<output>` 元素

*   **用途：** 表示**計算的結果**（例如由腳本執行的計算）。

```html
<form oninput="x.value = parseInt(a.value) + parseInt(b.value)" >
    <input type="range" id="a" value="50"> +
    <input type="number" id="b" value="50">=
    <output name="x" for="a b"></output>
</form>
```

## HTML5 新增表單屬性 (New Form Attributes)

HTML5 為 `<form>` 和 `<input>` 元素引入了幾個新屬性。

### `<form>` 元素的新屬性

| 屬性 | 說明 |
| :--- | :--- |
| **`autocomplete`** | 指定表單或輸入欄位是否應啟用自動完成功能。當啟用時，瀏覽器會根據使用者先前輸入的值自動完成欄位。 |
| **`novalidate`** | 布林屬性。如果存在，指定在提交表單時**不**應驗證表單資料（輸入）。 |

### `<input>` 元素的新屬性

| 屬性 | 說明 |
| :--- | :--- |
| **`formnovalidate`** | 布林屬性。用於提交表單的元素（如 `type="submit"` 或 `type="image"`）。如果存在，它會指定在提交時**不**應驗證表單。**它會覆蓋 `<form>` 元素的 `novalidate` 屬性。** |
| **`autofocus`** | 布林屬性。如果存在，指定當頁面載入時，該 `<input>` 元素應**自動獲得焦點**。 |
| **`formtarget`** | 用於提交表單的元素。指定接收表單提交後響應的**目標**（例如 `_blank`、`_self`）。**它會覆蓋 `<form>` 元素的 `target` 屬性。** |
| **`height` 和 `width`** | 指定 `<input>` 元素的高度和寬度。**注意：** 這些屬性**僅用於** `<input type="image">`。 |
| **`min` 和 `max`** | 指定 `<input>` 元素的**最小值**和**最大值**。**注意：** 適用於以下輸入類型：`number`、`range`、`date`、`datetime-local`、`month`、`time` 和 `week`。 |

### `autocomplete` 屬性

*   **開啟/關閉：** 可以對整個 `<form>` 設定 `autocomplete="on"` 或 `autocomplete="off"`。
*   **優先級：** 可以在特定的 `<input>` 欄位上設定 `autocomplete="off"`，即使整個表單設定為 `on`，反之亦然。

### `novalidate` 屬性

*   **用法：** `novalidate` 或 `novalidate="true"`。
*   **作用：** 阻止瀏覽器執行 HTML5 內建的表單驗證。

### `formtarget` 屬性值

| 值 | 說明 |
| :--- | :--- |
| `_blank` | 在新視窗或新標籤頁中顯示響應。 |
| `_self` | 在當前視窗中顯示響應（預設）。 |
| `_parent` | 在父框架中顯示響應。 |
| `_top` | 在整個視窗中顯示響應。 |
