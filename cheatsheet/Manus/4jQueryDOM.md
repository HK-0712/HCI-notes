# 4. jQuery DOM 操作 (jQuery DOM Manipulation)

jQuery 提供了高效的方法來操作文件物件模型（DOM）。您無需編寫大量程式碼即可修改元素的屬性值或提取 HTML 程式碼。

## 內容操作 (Content Manipulation)

### `html()` 方法

`selector.html()`：獲取匹配元素集合中**第一個**元素的 HTML 內容（相當於 JavaScript 的 `innerHTML`）。

**範例：** 點擊 `<div>` 時，獲取其 HTML 內容並顯示在 `<span>` 中。

```javascript
$(document).ready(function() {
    $("div").click(function () {
        var content = $(this).html();
        $("#result").text( content ); // 使用 text() 避免 HTML 內容被解析
    });
});
```

### `html( val )` 和 `text( val )`

* `selector.html( val )`：設定所有匹配元素的 HTML 內容。
* `selector.text( val )`：設定所有匹配元素的純文字內容。

## DOM 元素替換 (DOM Element Replacement)

### `replaceWith()` 方法

`selector.replaceWith( content )`：用指定的 HTML 內容或 DOM 元素替換所有匹配的元素。

**範例：** 點擊 `<div>` 時，將其替換為一個新的 `<h1>` 元素。

```javascript
$(document).ready(function() {
    $("div").click(function () {
        $(this).replaceWith("<h1 id='division'>JQuery is Great</h1>");
    });
});
```

### `replaceAll()` 方法

`selector.replaceAll( selector )`：用匹配的元素替換指定的選擇器所匹配的元素。

## 移除 DOM 元素 (Removing DOM Elements)

### `remove()` 方法

`selector.remove( [ expr ] )`：從 DOM 中移除所有匹配的元素。可選的 `expr` 參數用於過濾要移除的元素。

**範例：** 點擊 `<div>` 時，將其從 DOM 中移除。

```javascript
$(document).ready(function() {
    $("div").click(function () {
        $(this).remove( );
    });
});
```

### `empty()` 方法

`selector.empty()`：移除匹配元素集合中所有子節點（包括文字節點），但保留元素本身。

## 插入 DOM 元素 (Inserting DOM Elements)

### 外部插入 (External Insertion)

這些方法在匹配元素**外部**插入內容。

| 方法                                  | 說明                                                   |
| :------------------------------------ | :----------------------------------------------------- |
| `selector.after( content )`         | 在每個匹配元素**之後**插入內容。                 |
| `selector.before( content )`        | 在每個匹配元素**之前**插入內容。                 |
| `selector.insertAfter( selector )`  | 將匹配的元素插入到指定選擇器匹配的元素**之後**。 |
| `selector.insertBefore( selector )` | 將匹配的元素插入到指定選擇器匹配的元素**之前**。 |

**範例：** 點擊 `<div>` 時，在其前面插入一個新的 `<div>`。

```javascript
$(document).ready(function() {
    $("div").click(function () {
        $(this).before('<div class="div">new</div>' );
    });
});
```

### 內部插入 (Internal Insertion)

這些方法在匹配元素**內部**插入內容。

| 方法                               | 說明                                                                   |
| :--------------------------------- | :--------------------------------------------------------------------- |
| `selector.append( content )`     | 將內容附加到每個匹配元素**內部**的**末尾**。               |
| `selector.prepend( content )`    | 將內容附加到每個匹配元素**內部**的**開頭**。               |
| `selector.appendTo( selector )`  | 將匹配的元素附加到指定選擇器匹配的元素**內部**的**末尾**。 |
| `selector.prependTo( selector )` | 將匹配的元素附加到指定選擇器匹配的元素**內部**的**開頭**。 |

## 其他 DOM 操作方法

| 方法                       | 說明                                                                                    |
| :------------------------- | :-------------------------------------------------------------------------------------- |
| `clone( bool )`          | 複製匹配的 DOM 元素，可選參數 `bool` 指定是否複製事件處理器。                         |
| `wrap( elem/html )`      | 用指定的元素或 HTML 結構包裹每個匹配的元素。                                            |
| `wrapAll( elem/html )`   | 用單個元素包裹匹配元素集合中的**所有**元素。                                      |
| `wrapInner( elem/html )` | 用指定的元素或 HTML 結構包裹每個匹配元素的**內部子內容**。                        |
| `contents()`             | 獲取匹配元素內的所有子節點（包括文字節點），如果元素是 `<iframe>`，則獲取其內容文件。 |
| `end()`                  | 結束最近一次的「破壞性」操作，將匹配元素集合恢復到上一個狀態。                          |
| `find( selector )`       | 搜尋匹配元素集合的**後代**元素中符合指定選擇器的元素。                            |
| `parent( [selector] )`   | 獲取匹配元素的**直接父元素**。                                                    |
| `parents( [selector] )`  | 獲取匹配元素的**所有祖先元素**（除了根元素）。                                    |
| `children( [selector] )` | 獲取匹配元素的**直接子元素**。                                                    |
| `siblings( [selector] )` | 獲取匹配元素的**所有同級元素**。                                                  |
| `next( [selector] )`     | 獲取匹配元素的**緊鄰下一個同級元素**。                                            |
| `prev( [selector] )`     | 獲取匹配元素的**緊鄰上一個同級元素**。                                            |
| `nextAll( [selector] )`  | 獲取匹配元素**之後的所有同級元素**。                                              |
| `prevAll( [selector] )`  | 獲取匹配元素**之前的所有同級元素**。                                              |
| `offsetParent()`         | 返回匹配元素集合中第一個元素的**定位父元素**（positioned parent）。               |
| `offset()`               | 獲取第一個匹配元素相對於文件（document）的當前偏移量（以像素為單位）。                  |
| `position()`             | 獲取第一個匹配元素相對於其**偏移父元素**（offset parent）的頂部和左側位置。       |
