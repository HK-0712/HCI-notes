# 8. jQuery 效果 (jQuery Effects)

jQuery 提供了豐富的內建方法來創建視覺效果和動畫，同時也支持使用 jQuery UI 庫來實現更複雜的動畫。

## 隱藏與顯示 (Hide/Show)

`hide()` 和 `show()` 方法用於隱藏和顯示 HTML 元素。

### 語法

```javascript
$(selector).hide( [speed], [callback] );
$(selector).show( [speed], [callback] );
```

| 參數 | 說明 |
| :--- | :--- |
| **`[speed]`** | **可選**。指定隱藏/顯示的速度。可接受的值有 `"slow"`、`"fast"` 或以毫秒為單位的數字。 |
| **`[callback]`** | **可選**。在 `hide()` 或 `show()` 方法完成後執行的函式。 |

### `toggle()` 方法

`toggle()` 方法用於在 `hide()` 和 `show()` 之間切換。

```javascript
$("#toggle").click(function () {
    $("p").toggle();
});
```

## 淡入與淡出 (Fade)

jQuery 提供了 `fadeIn()`、`fadeOut()` 和 `fadeToggle()` 方法來控制元素的透明度，實現淡入淡出效果。

### `fadeIn()` / `fadeOut()` / `fadeToggle()`

| 方法 | 說明 |
| :--- | :--- |
| `fadeIn()` | 通過調整透明度，使元素淡入可見。 |
| `fadeOut()` | 通過調整透明度，使元素淡出並最終設定 `display: none`。 |
| `fadeToggle()` | 在 `fadeIn()` 和 `fadeOut()` 之間切換。 |

**範例：**
```javascript
$("#fadein").click(function () {
    $("#div1").fadeIn();
    $("#div2").fadeIn("slow");
    $("#div3").fadeIn(3000); // 3000 毫秒
});
```

## 滑動 (Slide)

jQuery 提供了 `slideUp()`、`slideDown()` 和 `slideToggle()` 方法來實現垂直滑動效果。

### `slideUp()` / `slideDown()` / `slideToggle()`

| 方法 | 說明 |
| :--- | :--- |
| `slideUp()` | 通過調整高度，使元素向上滑動隱藏。 |
| `slideDown()` | 通過調整高度，使元素向下滑動顯示。 |
| `slideToggle()` | 在 `slideUp()` 和 `slideDown()` 之間切換。 |

**範例：**
```javascript
$("#slidetoggle").click(function () {
    $("#panel").slideToggle();
});
```

## 自訂動畫 (Custom Animation)

### `animate()` 方法

`animate()` 方法用於創建自訂動畫。

### 語法

```javascript
$(selector).animate( params, [speed], [easing], [callback] );
```

| 參數 | 說明 |
| :--- | :--- |
| **`params`** | **必需**。定義要動畫化的 CSS 屬性。 |
| **`[speed]`** | **可選**。動畫持續時間。 |
| **`[easing]`** | **可選**。指定動畫的過渡效果（預設為 `"swing"`，即慢速開始和結束）。 |
| **`[callback]`** | **可選**。動畫完成後執行的函式。 |

**範例：** 將 `<div>` 元素向左移動 250 像素。
```javascript
$("#move").click(function () {
    $("div").animate({ left: '250px' });
});
```

## 停止動畫 (Stop Animation)

### `stop()` 方法

`stop()` 方法用於在動畫或效果完成之前停止它。它適用於所有 jQuery 效果函式。

### 語法

```javascript
$(selector).stop( [stopAll], [goToEnd] );
```

| 參數 | 說明 |
| :--- | :--- |
| **`[stopAll]`** | **可選**。布林值，指定是否清除動畫佇列。預設為 `false`（只停止當前活動的動畫）。 |
| **`[goToEnd]`** | **可選**。布林值，指定是否立即完成當前動畫。預設為 `false`。 |

**範例：**
```javascript
$("#stop").click(function () {
    $("#panel").stop(); // 停止當前在 #panel 上執行的動畫
});
```

## 回呼函式 (Callback Function)

**回呼函式**會在當前效果 **100% 完成後**執行。

**範例：** 在 `toggle()` 完成後，更新文字內容。
```javascript
$("#callback").click(function () {
    $("p").toggle(2000, function () {
        $("#panel").text("Action completed");
    });
});
```

## 鏈式呼叫 (Chaining Method)

**鏈式呼叫**允許您在單個語句中對同一個元素執行多個 jQuery 方法。

*   **優點：** 瀏覽器無需多次尋找相同的元素。
*   **格式：** 語法不嚴格，可以為了可讀性而使用換行和縮排。

**範例：**
```javascript
$("#p1").css("color", "red")
    .animate({ "left": "250px" }, 2000)
    .slideUp(2000)
    .slideDown(2000);
```

## jQuery UI 效果

**jQuery UI** 是一個建立在 jQuery 函式庫之上的使用者介面互動、效果、小工具和主題的精選集合。

### 使用 jQuery UI 效果

要使用 jQuery UI 效果，您需要先在網頁中引入 **jQuery UI 函式庫**。

### `.effect()` 方法

這是應用 jQuery UI 視覺效果的主要方法：

```javascript
$(selector).effect( effectType, [options], [speed], [callback] );
```

| 參數 | 說明 |
| :--- | :--- |
| **`effectType`** | 指定視覺效果的類型（例如：`'fold'`、`'puff'`、`'shake'`）。 |
| **`[options]`** | **可選**。包含特定於所選效果的設定物件（例如：`'slide'` 效果的方向 `direction`）。 |
| **`[speed]`** | **可選**。動畫運行的時間（毫秒）或關鍵字（`'slow'` 或 `'fast'`）。 |
| **`[callback]`** | **可選**。效果完成後執行的回呼函式。 |

### jQuery UI 效果類型

| 效果類型 | 說明 |
| :--- | :--- |
| **Blind** | 像百葉窗一樣隱藏或顯示元素。 |
| **Bounce** | 使元素垂直或水平彈跳 N 次。 |
| **Clip** | 垂直或水平裁剪元素。 |
| **Drop** | 使元素像掉落一樣消失或出現。 |
| **Explode** | 將元素炸開成多個碎片。 |
| **Fold** | 像折紙一樣折疊元素。 |
| **Highlight** | 用定義的顏色突出顯示背景。 |
| **Puff** | 縮放並淡出動畫，創建膨脹效果。 |
| **Pulsate** | 使元素的透明度多次脈衝。 |
| **Scale** | 按百分比因子縮小或放大元素。 |
| **Shake** | 使元素垂直或水平搖晃 N 次。 |
| **Size** | 將元素調整為指定的寬度和高度。 |
| **Slide** | 使元素滑出視口。 |
| **Transfer** | 將一個元素的輪廓轉移到另一個元素。 |
