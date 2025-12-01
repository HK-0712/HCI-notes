# 14. HTML5 新增輸入類型與元素 (New Input Types and Elements)

HTML5 引入了許多新的 `<input>` 類型和表單元素，以提供更好的輸入控制和資料驗證。

## 4. 新增輸入類型 (New Input Types)

這些新的輸入類型允許瀏覽器根據類型提供特定的使用者介面（例如顏色選擇器、日期選擇器）和內建的資料驗證。

### 顏色與格式資料類型

| 類型 | 說明 | 範例 |
| :--- | :--- | :--- |
| **`color`** | 用於顏色資料。輸入值必須是十六進制值（如 `#FF8040`）。瀏覽器可能顯示顏色選擇器。 | `<input type="color" name="color" />` |
| **`email`** | 用於電子郵件地址。瀏覽器會驗證輸入是否為有效的電子郵件格式。 | `<input type="email" />` |
| **`tel`** | 用於電話號碼。瀏覽器將其視為常規文字欄位，但其主要目的是優化移動設備上的鍵盤佈局。可以使用 `pattern` 屬性進行驗證。 | `<input type="tel" />` |
| **`url`** | 用於 URL 地址。瀏覽器會驗證輸入是否為有效的 URL 格式。 | `<input type="url" />` |

### 搜尋與日期時間類型

| 類型 | 說明 | 範例 |
| :--- | :--- | :--- |
| **`search`** | 用於搜尋欄位。行為類似常規文字欄位，但在某些瀏覽器（如 Chrome）中會顯示清除按鈕。可選的 `results` 屬性（Safari）指定最近搜尋的數量。 | `<input type="search" results="2" />` |
| **`datetime-local`** | 用於日期和時間（不含時區）。 | `<input type="datetime-local" />` |
| **`date`** | 用於日期。 | `<input type="date" />` |
| **`time`** | 用於時間。 | `<input type="time" />` |
| **`month`** | 用於月份和年份。 | `<input type="month" />` |
| **`week`** | 用於週和年份。 | `<input type="week" />` |

### 數值類型

| 類型 | 說明 | 範例 |
| :--- | :--- | :--- |
| **`number`** | 用於數值。可以設定限制。 | `<input type="number" min="1" max="5"/>` |
| **`range`** | 用於包含在範圍內的數值。瀏覽器可能將其顯示為滑塊控制項。 | `<input type="range" min="1" max="10" />` |

#### 數值限制屬性

*   **`max`：** 指定允許的最大值。
*   **`min`：** 指定允許的最小值。
*   **`step`：** 指定合法的數字間隔。
*   **`value`：** 指定預設值。

## 新增表單元素與屬性

### `placeholder` 屬性

`placeholder` 屬性用於在輸入欄位為空時顯示提示文字。

```html
<input type="text" placeholder="Input a number here" />
```

### `<datalist>` 元素

`<datalist>` 元素為 `<input>` 元素指定了一組預定義的選項列表，用於提供「**自動完成**」功能。

*   使用 `<input>` 元素的 `list` 屬性將其與 `<datalist>` 元素綁定。

```html
<input list="sportlist" type="text" id="sport" name="sport" />
<datalist id="sportlist">
    <option label="Baseball" value="Baseball" />
    <!-- ... 其他選項 ... -->
</datalist>
```

### `<output>` 元素

`<output>` 元素表示**計算結果**（例如由腳本執行的計算）。它通常與 `oninput` 事件一起使用。

```html
<form oninput="x.value=range.value">
    <!-- ... input elements ... -->
    <output name="x" ></output>
</form>
```

### `multiple` 屬性（用於檔案上傳）

在 `<input type="file">` 中添加 `multiple` 屬性，允許使用者選擇多個檔案進行上傳。

```html
<input multiple type="file" id="upload" name="upload" />
```

### `<progress>` 元素

`<progress>` 元素表示任務的完成進度。

```html
<progress value="45" max="100">
    <span>45</span>% complete <!-- 瀏覽器不支援時的備用內容 -->
</progress>
```

### `<meter>` 元素

`<meter>` 元素用於測量範圍內的值（例如磁碟空間使用量、投票結果）。

| 屬性 | 說明 |
| :--- | :--- |
| `min` | 允許的最小值（預設為 0）。 |
| `max` | 允許的最大值。 |
| `value` | 實際值（必須存在）。 |
| `low` | 視為低值的範圍上限。 |
| `high` | 視為高值的範圍下限。 |
| `optimum` | 最佳值。 |

**範例：**
```html
<meter value="91" min="0" max="100" low="40" high="90" optimum="100">A+</meter>
```

#### `<meter>` 顏色規則

`<meter>` 元素的顏色通常根據 `value` 相對於 `low`、`high` 和 `optimum` 的位置變化：

*   **如果 `optimum` 在 `low` 和 `high` 之間：**
    *   `value < low` 或 `value > high`：黃色。
    *   否則：綠色。
*   **如果 `optimum` > `high`：**
    *   `value < low`：紅色。
    *   `low <= value < high`：黃色。
    *   `value >= high`：綠色。
*   **如果 `optimum` < `low`：**
    *   `value > high`：紅色。
    *   `low < value <= high`：黃色。
    *   `value <= low`：綠色。
