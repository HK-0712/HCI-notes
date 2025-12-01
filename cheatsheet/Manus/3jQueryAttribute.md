# 3. jQuery 屬性 (jQuery Attributes)

jQuery 提供了強大的方法來操作 HTML 元素的屬性（Attributes）和類別（Classes）。

## 屬性 (Attributes)

HTML 元素的屬性在 JavaScript 中通常作為 DOM 節點的屬性（Properties）存在。常見的屬性包括：`className`、`tagName`、`id`、`href`、`title`、`rel`、`src` 等。

例如，對於以下 `<img>` 元素：
```html
<img id="myImage" src="image.gif" alt="An image"
class="someClass" title="This is an image"/>
```
*   **標籤名稱 (Tag Name)** 是 `img`。
*   **屬性 (Attributes)** 是 `id`、`src`、`alt`、`class` 和 `title`，每個屬性都包含一個名稱和一個值。

### `attr()` 方法

`attr()` 方法用於獲取或設定元素的屬性值。

#### 獲取屬性值

`selector.attr( attributeName )`：獲取匹配元素集合中**第一個**元素的指定屬性值。

**範例：** 獲取 `<em>` 元素的 `title` 屬性值。
```javascript
$(document).ready(function() {
    var title = $("em").attr("title"); // 獲取第一個 <em> 的 title 屬性值
    $("#divid").text(title);           // 將該值設定為 id="divid" 元素的文字內容
});
```

#### 設定屬性值

`selector.attr( attributeName, value )`：為所有匹配的元素設定單個屬性值。

**範例：** 設定 `id="myimg"` 元素的 `src` 屬性。
```javascript
$(document).ready(function() {
    $("#myimg").attr("src", "photo1.jpg"); // 將 id="myimg" 的 src 屬性值設定為 "photo1.jpg"
});
```

`selector.attr( properties )`：使用鍵/值物件為所有匹配的元素設定多個屬性。

**範例：** 設定多個屬性。
```javascript
$("input").attr({
    value: "",
    title: "Please enter a value"
});
```

`selector.attr( key, fn )`：為所有匹配的元素設定單個屬性，其值由函式計算得出。

### `removeAttr()` 方法

`selector.removeAttr( name )`：從每個匹配的元素中移除一個屬性。

**範例：** 移除所有連結的 `target` 屬性。
```javascript
$("a").removeAttr("target");
```

## 類別 (Classes) 操作

jQuery 提供了一組方法來操作元素的 CSS 類別，從而輕鬆地套用或移除樣式。

### `addClass()` 方法

`selector.addClass( classes )`：將指定的樣式表套用到所有匹配的元素上。

**範例：**
```javascript
$(document).ready(function() {
    $("em").addClass("selected");      // 為所有 <em> 元素添加 class="selected"
    $("#myid").addClass("highlight"); // 為 id="myid" 元素添加 class="highlight"
});
```

### `removeClass()` 方法

`selector.removeClass( class )`：從匹配的元素集合中移除所有或指定的類別。

### `toggleClass()` 方法

`selector.toggleClass( class )`：如果指定的類別不存在，則添加它；如果存在，則移除它。

### `hasClass()` 方法

`selector.hasClass( class )`：如果匹配的元素集合中至少有一個元素具有指定的類別，則返回 `true`。

**範例：** 檢查最後一個 `<p>` 元素是否具有 `selected` 類別。
```javascript
$("p:last").hasClass("selected");
```

## 內容操作方法 (Content Manipulation Methods)

這些方法用於獲取或設定元素的內容（HTML 或純文字）以及表單元素的值。

| 方法 | 說明 | 範例 |
| :--- | :--- | :--- |
| **`html()`** | 獲取第一個匹配元素的 HTML 內容 (`innerHTML`)。 | `$("p").html()` |
| **`html( val )`** | 設定所有匹配元素的 HTML 內容。 | `$("div").html("Hello World")` |
| **`text()`** | 獲取所有匹配元素的組合純文字內容。 | `$("p").text()` |
| **`text( val )`** | 設定所有匹配元素的純文字內容。 | `$("p").text("<i>Hello World</i>")` |
| **`val()`** | 獲取第一個匹配元素的輸入值。 | `$("input:checkbox:checked").val()` |
| **`val( val )`** | 設定所有匹配元素的值屬性。對於 `<input>` 元素，設定其值；對於 `<select>` 元素，選中匹配的 `<option>`；對於複選框或單選按鈕，選中值匹配的按鈕。 | `$("select").val("Orange")` |

**`val( val )` 範例：**

*   **設定輸入框值：** `$("input").val("on")`
*   **選中下拉選單選項：** `$("select").val("Orange")`
*   **選中多個下拉選單選項：** `$("select").val(["Orange", "Mango"])` (如果 `<select>` 允許多選)
*   **選中單選/複選框：** `$("input").val("on")` 會選中所有 `value="on"` 的單選或複選框。
