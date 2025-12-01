# 5. jQuery CSS 操作 (jQuery CSS)

jQuery 提供了多種方法來輕鬆操作元素的 CSS 樣式和尺寸。

## 樣式操作 (CSS Manipulation)

### `css()` 方法

`css()` 方法是應用任何 CSS 屬性的主要方式。

#### 設定單個 CSS 屬性

```javascript
selector.css( PropertyName, PropertyValue );
```

**範例：** 將列表中的第三個項目（索引為 2）的文字顏色設定為紅色。
```javascript
$(document).ready(function() {
    $("li").eq(2).css("color", "red");
});
```

#### 設定多個 CSS 屬性

```javascript
selector.css( {key1:val1, key2:val2 .... keyN:valN} );
```

**範例：** 同時設定顏色和背景顏色。
```javascript
$(document).ready(function() {
    $("li").eq(2).css({
        "color": "red",
        "background-color": "green"
    });
});
```

#### 獲取 CSS 屬性值

```javascript
selector.css( name );
```

**範例：** 獲取第一個 `<div>` 元素的 `background-color` 屬性值。
```javascript
var bgColor = $("div:first").css("background-color");
```

## 尺寸和位置操作 (Dimensions and Position)

jQuery 提供了一組方法來獲取和設定元素的寬度、高度、內部尺寸、外部尺寸、偏移量和滾動位置。

### 寬度和高度 (Width and Height)

| 方法 | 說明 |
| :--- | :--- |
| `width()` | 獲取第一個匹配元素當前計算的像素寬度。 |
| `width( val )` | 設定所有匹配元素的 CSS 寬度。 |
| `height()` | 獲取第一個匹配元素當前計算的像素高度。 |
| `height( val )` | 設定所有匹配元素的 CSS 高度。 |

**範例：** 設定第一個 `<div>` 的寬度和高度。
```javascript
$(document).ready(function() {
    $("div:first").width(100).height(200);
});
```

### 內部和外部尺寸 (Inner and Outer Dimensions)

| 方法 | 說明 |
| :--- | :--- |
| `innerWidth()` | 獲取第一個匹配元素的**內部寬度**（包括內邊距 `padding`，不包括邊框 `border`）。 |
| `innerHeight()` | 獲取第一個匹配元素的**內部高度**（包括內邊距 `padding`，不包括邊框 `border`）。 |
| `outerWidth( [margin] )` | 獲取第一個匹配元素的**外部寬度**（預設包括內邊距和邊框；如果傳入 `true`，則包括外邊距 `margin`）。 |
| `outerHeight( [margin] )` | 獲取第一個匹配元素的**外部高度**（預設包括內邊距和邊框；如果傳入 `true`，則包括外邊距 `margin`）。 |

### 滾動位置 (Scroll Position)

| 方法 | 說明 |
| :--- | :--- |
| `scrollLeft()` | 獲取第一個匹配元素的**水平滾動偏移量**。 |
| `scrollLeft( val )` | 設定所有匹配元素的水平滾動偏移量。 |
| `scrollTop()` | 獲取第一個匹配元素的**垂直滾動偏移量**。 |
| `scrollTop( val )` | 設定所有匹配元素的垂直滾動偏移量。 |

**範例：** 設定 `class="demo"` 元素的水平和垂直滾動位置。
```javascript
$(document).ready(function(){
    $("div.demo").scrollLeft(300).scrollTop(200);
});
```

### 偏移量和位置 (Offset and Position)

| 方法 | 說明 |
| :--- | :--- |
| `offset()` | 獲取第一個匹配元素相對於**文件**（document）的當前偏移量（`top` 和 `left`）。 |
| `position()` | 獲取第一個匹配元素相對於其**偏移父元素**（offset parent）的頂部和左側位置。 |
| `offsetParent()` | 返回一個 jQuery 集合，其中包含第一個匹配元素的**定位父元素**（positioned parent）。 |

## jQuery CSS 方法總結

| 方法 | 說明 |
| :--- | :--- |
| `css( name )` | 返回第一個匹配元素的樣式屬性值。 |
| `css( name, value )` | 設定所有匹配元素的單個樣式屬性。 |
| `css( properties )` | 設定所有匹配元素的多個樣式屬性。 |
| `height()` / `height( val )` | 獲取/設定元素的高度。 |
| `width()` / `width( val )` | 獲取/設定元素的寬度。 |
| `innerHeight()` / `innerWidth()` | 獲取元素的內部高度/寬度（含內邊距）。 |
| `outerHeight()` / `outerWidth()` | 獲取元素的外部高度/寬度（含內邊距和邊框，可選含外邊距）。 |
| `offset()` | 獲取元素相對於文件的偏移量。 |
| `position()` | 獲取元素相對於其偏移父元素的位置。 |
| `offsetParent()` | 返回元素的定位父元素。 |
| `scrollLeft()` / `scrollLeft( val )` | 獲取/設定元素的水平滾動偏移量。 |
| `scrollTop()` / `scrollTop( val )` | 獲取/設定元素的垂直滾動偏移量。 |
