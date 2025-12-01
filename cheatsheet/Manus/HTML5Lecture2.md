# 12. HTML5 拖放 (Drag and Drop)

**拖放 (Drag and drop)** 是一種常見的功能，即「抓取」一個物件並將其拖曳到另一個位置。在 HTML5 中，拖放是標準的一部分，任何元素都可以被設定為可拖曳。

## 實現拖放的步驟

實現 HTML5 拖放功能主要涉及三個關鍵事件和相關屬性：

### 1. 使元素可拖曳 (Make an Element Draggable)

要使一個元素可拖曳，需要將其 `draggable` 屬性設定為 `true`。

```html
<img draggable="true">
```

### 2. 拖曳開始時：`ondragstart`

`ondragstart` 屬性會呼叫一個函式（例如 `drag(event)`），該函式指定了要拖曳的資料。

*   **`dataTransfer.setData()` 方法：** 設定被拖曳資料的類型和值。

**範例：**
```javascript
function drag(ev) {
    // 設定拖曳資料的類型為 "Text"，值為被拖曳元素的 ID
    ev.dataTransfer.setData("Text", ev.target.id);
}
```

### 3. 拖曳經過時：`ondragover`

`ondragover` 事件指定了拖曳的資料可以被放置的位置。

*   **阻止預設處理：** 預設情況下，資料/元素不能被放置在其他元素中。要允許放置，我們必須阻止元素的預設處理。
*   **`event.preventDefault()` 方法：** 用於阻止 `ondragover` 事件的預設處理。

**範例：**
```javascript
// 在允許放置的目標元素上設定 ondragover 事件處理函式
function allowDrop(ev) {
    ev.preventDefault(); // 允許放置
}
```

### 4. 放置時：`ondrop`

當拖曳的資料被放置時，會發生 `drop` 事件。`ondrop` 屬性會呼叫一個函式（例如 `drop(event)`）。

*   **`event.preventDefault()`：** 再次呼叫以確保瀏覽器不會執行任何預設的放置行為。
*   **`dataTransfer.getData()` 方法：** 獲取被拖曳的資料。

**範例：**
```javascript
function drop(ev) {
    ev.preventDefault();
    // 獲取被拖曳的資料（即元素的 ID）
    var data = ev.dataTransfer.getData("Text");
    // 將被拖曳的元素附加到放置目標元素中
    ev.target.appendChild(document.getElementById(data));
}
```

## 拖放事件總結

| 事件 | 發生時機 | 說明 |
| :--- | :--- | :--- |
| `ondragstart` | 當使用者開始拖曳元素時。 | 設定要傳輸的資料。 |
| `ondrag` | 在拖曳元素時持續觸發。 | |
| `ondragenter` | 當被拖曳元素進入有效放置目標時。 | |
| `ondragover` | 當被拖曳元素在有效放置目標上移動時。 | **必須**呼叫 `preventDefault()` 以允許放置。 |
| `ondragleave` | 當被拖曳元素離開有效放置目標時。 | |
| `ondrop` | 當被拖曳元素被放置在有效放置目標上時。 | 處理放置操作，獲取資料並移動元素。 |
| `ondragend` | 當拖曳操作結束時（無論是否成功放置）。 | |
