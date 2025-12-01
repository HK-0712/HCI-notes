# 11. HTML5 簡介與 Canvas (Introduction to HTML5 and Canvas)

## 什麼是 HTML5？

**HTML5** 是 HTML 的新標準。上一個版本 HTML 4.01 發佈於 1999 年。儘管 HTML5 仍在發展中，但主流瀏覽器已經支援許多新的 HTML5 元素和 API。

### HTML5 背後的哲學

1.  **指定當前瀏覽器行為：** 規範可互操作的當前瀏覽器行為。
2.  **首次定義錯誤處理：** 首次為錯誤處理定義了明確的規範。
3.  **更輕鬆的 Web 應用程式編寫：** 使 Web 應用程式的編寫更加容易。
4.  **減少對外部外掛程式的需求：** 減少對 Flash 等外部外掛程式的依賴。
5.  **更多標記取代腳本：** 使用更多的 HTML 標記來取代複雜的 JavaScript 腳本。
6.  **設備獨立性：** HTML5 應該是設備獨立的。
7.  **開發過程公開透明：** 開發過程對公眾可見。

## 1. Canvas (畫布)

**HTML5 `<canvas>` 元素**用於通過腳本（通常是 JavaScript）**即時**繪製圖形。

*   `<canvas>` 元素本身**只是一個容器**，用於放置圖形。您必須使用腳本來實際繪製圖形。
*   Canvas 提供了多種方法來繪製路徑、方框、圓形、文字以及添加圖像。

### 創建 Canvas

Canvas 是 HTML 頁面上的一個矩形區域，使用 `<canvas>` 元素指定。

```html
<canvas id="myCanvas" width="200" height="100" style="border:1px solid #000000;">
    <!-- 瀏覽器不支援時的備用內容 -->
    Your browser does not support the HTML5 canvas tag.
</canvas>
```

### 繪製圖形的步驟

1.  **獲取 Canvas 元素：**
    ```javascript
    var c = document.getElementById("myCanvas");
    ```
2.  **獲取 2D 渲染上下文：** 必須傳遞字串 `"2d"` 給 `getContext()` 方法。
    ```javascript
    var ctx = c.getContext("2d");
    ```
    `getContext("2d")` 物件是一個內建的 HTML5 物件，具有許多用於繪製路徑、方框、圓形、文字、圖像等的方法和屬性。

### 繪製矩形 (Rectangles)

*   **`ctx.fillStyle`：** 設定填充顏色、漸變或圖案。預設為 `#000000` (黑色)。
*   **`ctx.fillRect(x, y, width, height)`：** 繪製一個使用當前填充樣式填充的矩形。

**範例：** 繪製一個紅色的 150x75 矩形。
```javascript
ctx.fillStyle = "#FF0000";
ctx.fillRect(0, 0, 150, 75);
```

### Canvas 座標系統

Canvas 是一個二維網格。

*   **左上角**的座標是 **(0, 0)**。
*   `fillRect(0, 0, 150, 75)` 表示從左上角 (0, 0) 開始，繪製一個 150 像素寬、75 像素高的矩形。

### 繪製路徑 (Paths)

要繪製直線，需要使用以下方法：

*   **`moveTo(x, y)`：** 定義線條的起點。
*   **`lineTo(x, y)`：** 定義線條的終點。
*   **`stroke()`：** 實際繪製線條（「墨水」方法）。

### 繪製圓形 (Circles)

要繪製圓形，使用以下方法：

*   **`arc(x, y, r, start, stop)`：** 繪製一個圓弧。
    *   `(x, y)`：圓心座標。
    *   `r`：半徑。
    *   `start`：起始角度（弧度）。
    *   `stop`：結束角度（弧度）。
*   **`beginPath()`：** 開始一個新路徑。
*   **`stroke()` 或 `fill()`：** 實際繪製圓形。

**範例：** 繪製一個完整的圓形。
```javascript
ctx.beginPath();
ctx.arc(95, 50, 40, 0, 2 * Math.PI); // 2 * Math.PI 是一個完整的圓
ctx.stroke();
```

### 繪製文字 (Text)

繪製文字最重要的屬性和方法是：

*   **`font`：** 定義文字的字體屬性。
*   **`fillText(text, x, y)`：** 在 Canvas 上繪製「填充」文字。
*   **`strokeText(text, x, y)`：** 在 Canvas 上繪製文字（無填充）。

### 漸變 (Gradients)

漸變可用於填充矩形、圓形、線條、文字等。Canvas 支援兩種漸變：

1.  **線性漸變 (Linear Gradient)：**
    *   `createLinearGradient(x, y, x1, y1)`：創建一個線性漸變。
2.  **放射狀/圓形漸變 (Radial/Circular Gradient)：**
    *   `createRadialGradient(x, y, r, x1, y1, r1)`：創建一個放射狀漸變。

**使用漸變的步驟：**

1.  創建一個漸變物件（例如 `grd = ctx.createRadialGradient(...)`）。
2.  使用 `addColorStop(position, color)` 方法添加一個或多個顏色停止點。
    *   `position` 介於 0 到 1 之間。
3.  將 `fillStyle` 或 `strokeStyle` 屬性設定為該漸變物件。
4.  繪製形狀。

### 繪製圖像 (Images)

要將圖像繪製到 Canvas 上，使用以下方法：

*   **`drawImage(image, x, y)`：** 在指定位置繪製圖像。

**範例：**
```javascript
var img = document.getElementById("NWLOGO"); // 獲取圖像元素
ctx.drawImage(img, 10, 10); // 在 (10, 10) 處繪製圖像
```
