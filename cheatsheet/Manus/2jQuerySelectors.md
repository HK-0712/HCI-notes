# 2. jQuery 選擇器 (jQuery Selectors)

**jQuery 選擇器**是一個函式，它利用表達式從 DOM 中找出符合給定條件的匹配元素。

## $() 工廠函式 (The $() factory function)

在 jQuery 中，`$()` 函式是選擇器的核心，它接受一個字串參數，該參數定義了要選擇的元素。

| 選擇器類型 | 範例 | 說明 |
| :--- | :--- | :--- |
| **標籤名稱 (Tag Name)** | `$('p')` | 選取文件中的所有 `<p>` 段落元素。 |
| **標籤 ID (Tag ID)** | `$('#some-id')` | 選取文件中 ID 為 `some-id` 的單一元素。 |
| **標籤類別 (Tag Class)** | `$('.some-class')` | 選取文件中所有 class 為 `some-class` 的元素。 |

## 如何使用選擇器？

jQuery 選擇器基於 CSS 選擇器，並擴展了許多自訂選擇器。

### 基本選擇器

| 選擇器 | 說明 | 範例 |
| :--- | :--- | :--- |
| `Name` | 選取所有與給定元素名稱匹配的元素。 | `$("p")` |
| `#ID` | 選取與給定 ID 匹配的單一元素。 | `$("#myid")` |
| `.Class` | 選取所有與給定 Class 匹配的元素。 | `$(".myclass")` |
| `Universal (*)` | 選取 DOM 中所有可用的元素。 | `$("button").click(function(){ $("*").hide(); });` |
| `Multiple Elements E, F, G` | 選取所有指定選擇器 E、F 或 G 的組合結果。 | `$("code, em, strong")` |
| `$(this)` | 選取當前操作的元素（通常在事件處理函式中使用）。 | `$(this).hide()` |
| `p.intro` | 選取所有 class 為 `intro` 的 `<p>` 元素。 | `$("p.intro").hide()` |

### 階層選擇器 (Hierarchy Selectors)

| 選擇器 | 說明 | 範例 |
| :--- | :--- | :--- |
| `ancestor descendant` | 選取所有 `descendant` 元素，這些元素是 `ancestor` 元素的後代。 | `$("#container p")` |
| `parent > child` | 選取所有 `child` 元素，這些元素是 `parent` 元素的直接子元素。 | `$("p > *")` (選取 `<p>` 元素的所有子元素) |
| `prev + next` | 選取緊接在 `prev` 元素之後的 `next` 元素。 | `$("strong + em")` |
| `prev ~ siblings` | 選取所有跟在 `prev` 元素之後的 `siblings` 元素。 | `$("p ~ ul")` |

### 屬性選擇器 (Attribute Selectors)

| 選擇器 | 說明 | 範例 |
| :--- | :--- | :--- |
| `[attribute]` | 選取具有指定屬性的元素。 | `$("a[@rel]")` |
| `[attribute=value]` | 選取屬性值完全等於 `value` 的元素。 | `$("input[@name=myname]")` |
| `[attribute^=value]` | 選取屬性值以 `value` 開頭的元素。 | `$("input[@name^=myname]")` |
| `[attribute$=value]` | 選取屬性值以 `value` 結尾的元素。 | `$("a[@rel$=self]")` |
| `[attribute*=value]` | 選取屬性值包含 `value` 的元素。 | `$("a[@href*=domain.com]")` |

### 內容過濾選擇器 (Content Filtering Selectors)

| 選擇器 | 說明 | 範例 |
| :--- | :--- | :--- |
| `:empty` | 選取沒有子元素（包括文字節點）的元素。 | `$("p:empty")` |
| `:has(selector)` | 選取包含符合 `selector` 元素的元素。 | `$("div[p]")` (選取包含 `<p>` 元素的 `<div>`) |

### 可見性過濾選擇器 (Visibility Filtering Selectors)

| 選擇器 | 說明 | 範例 |
| :--- | :--- | :--- |
| `:visible` | 選取所有可見的元素。 | `$("li:visible")` |
| `:hidden` | 選取所有隱藏的元素。 | `$("li:hidden")` |

### 順序過濾選擇器 (Positional Filtering Selectors)

| 選擇器 | 說明 | 範例 |
| :--- | :--- | :--- |
| `:first` | 選取第一個匹配的元素。 | `$("li:first")` |
| `:last` | 選取最後一個匹配的元素。 | `$("li:last")` |
| `:even` | 選取索引值為偶數的元素（索引從 0 開始）。 | `$("tr:even")` |
| `:odd` | 選取索引值為奇數的元素。 | `$("tr:odd")` |
| `:eq(index)` | 選取索引值等於 `index` 的元素。 | `$("li:eq(2)")` (選取第三個 `<li>` 元素) |
| `:lt(index)` | 選取索引值小於 `index` 的元素。 | `$("li:lt(2)")` (選取前兩個 `<li>` 元素) |
| `:gt(index)` | 選取索引值大於 `index` 的元素。 | `$("li:gt(1)")` (選取第二個之後的所有 `<li>` 元素) |
| `:first-child` | 選取作為其父元素的第一個子元素的元素。 | `$("ul li:first-child")` |

### 表單選擇器 (Form Selectors)

| 選擇器 | 說明 | 範例 |
| :--- | :--- | :--- |
| `:input` | 選取所有表單元素 (`<input>`, `<select>`, `<textarea>`, `<button>`)。 | |
| `:text` | 選取所有 `type="text"` 的 `<input>` 元素。 | |
| `:radio` | 選取所有單選按鈕。 | |
| `:checked` | 選取所有被選中的元素（單選框、複選框）。 | |

## 範例：表格列的樣式設定

使用 `:even` 選擇器來設定表格中偶數行的背景顏色：

```javascript
$(document).ready(function(){
    // 選取所有索引為偶數的 <tr> 元素，並將背景顏色設為黃色
    $("tr:even").css("background-color","yellow");
});
```

## 範例：選取第一個子元素

選取 `<ul>` 元素中的第一個 `<li>` 元素並隱藏它：

```javascript
$(document).ready(function(){
    $("button").click(function(){
        // 選取第一個 <li> 元素
        $("ul li:first").hide();
    });
});
```

## 範例：選取第一個子元素（CSS 偽類）

選取作為其父元素的第一個子元素的所有 `<li>` 元素並隱藏它：

```javascript
$(document).ready(function(){
    $("button").click(function(){
        // 選取作為其父元素的第一個子元素的所有 <li> 元素
        $("ul li:first-child").hide();
    });
});
```
