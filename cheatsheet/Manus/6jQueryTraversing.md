# 6. jQuery 遍歷 (jQuery Traversing)

**jQuery 遍歷**（Traversing）指的是「移動穿梭」，用於根據 HTML 元素之間**相對於彼此的關係**來「尋找」（或選取）HTML 元素。您可以從一個選取開始，然後穿梭於該選取中，直到到達您想要的元素。

## 家族樹概念 (Family Tree Concept)

在 DOM 結構中，元素之間的關係可以用家族樹來比喻：

*   **祖先 (Ancestor)：** 父元素、祖父元素等。
*   **父元素 (Parent)：** 元素的直接上級。
*   **子元素 (Child)：** 元素的直接下級。
*   **後代 (Descendant)：** 子元素、孫元素等。
*   **同級元素 (Sibling)：** 具有相同父元素的元素。

**範例：**
*   `<div>` 元素是 `<ul>` 的**父元素**，是其內部所有元素的**祖先**。
*   `<ul>` 元素是兩個 `<li>` 元素的**父元素**，是 `<div>` 的**子元素**。
*   左邊的 `<li>` 元素是 `<span>` 的**父元素**，是 `<ul>` 的**子元素**，是 `<div>` 的**後代**。
*   兩個 `<li>` 元素是**同級元素**（它們共享相同的父元素 `<ul>`）。

## 遍歷方法

jQuery 遍歷方法可以分為以下幾類：

### 向上遍歷 (Traversing Up)

| 方法 | 說明 | 範例 |
| :--- | :--- | :--- |
| `parent( [selector] )` | 獲取匹配元素的**直接父元素**。 | `$("span").parent()` |
| `parents( [selector] )` | 獲取匹配元素的**所有祖先元素**（直到根元素）。可選參數用於過濾。 | `$("span").parents("ul")` |
| `offsetParent()` | 返回匹配元素集合中第一個元素的**定位父元素**。 | |

### 向下遍歷 (Traversing Down)

| 方法 | 說明 | 範例 |
| :--- | :--- | :--- |
| `children( [selector] )` | 獲取匹配元素的**所有直接子元素**。可選參數用於過濾。 | `$("div").children()` |
| `find( selector )` | 搜尋匹配元素集合的**所有後代元素**中符合指定選擇器的元素。 | `$("p").find("span")` |
| `contents()` | 獲取匹配元素內的所有子節點（包括文字節點）。 | |

### 橫向遍歷 (Traversing Sideways - Siblings)

| 方法 | 說明 | 範例 |
| :--- | :--- | :--- |
| `siblings( [selector] )` | 獲取匹配元素的**所有同級元素**。可選參數用於過濾。 | `$("h2").siblings()` |
| `next( [selector] )` | 獲取匹配元素的**緊鄰下一個同級元素**。 | |
| `nextAll( [selector] )` | 獲取匹配元素**之後的所有同級元素**。 | `$("h2").nextAll()` |
| `prev( [selector] )` | 獲取匹配元素的**緊鄰上一個同級元素**。 | |
| `prevAll( [selector] )` | 獲取匹配元素**之前的所有同級元素**。 | `$("h2").prevAll()` |

### 過濾 (Filtering)

這些方法用於從當前的匹配元素集合中縮小或擴大選取範圍。

| 方法 | 說明 | 範例 |
| :--- | :--- | :--- |
| `eq( index )` | 將匹配元素集合縮減為**單個元素**（指定索引）。 | `$("li").eq(2)` |
| `filter( selector/fn )` | 移除不匹配指定選擇器或函式的元素。 | `$("li").filter(".middle")` |
| `not( selector )` | 移除匹配指定選擇器的元素。 | `$("li").not(".myclass")` |
| `is( selector )` | 檢查當前選取是否匹配表達式，如果至少一個元素匹配則返回 `true`。 | |
| `slice( start, [end] )` | 選取匹配元素集合的一個**子集**。 | |
| `add( selector )` | 將更多元素（由給定選擇器匹配）添加到匹配元素集合中。 | |
| `andSelf()` / `addBack()` | 將**前一個**選取添加到當前選取中。 | |
| `end()` | 結束最近一次的「破壞性」操作，將匹配元素集合恢復到**前一個狀態**。 | |
| `map( callback )` | 將 jQuery 物件中的一組元素轉換為另一個值集合（jQuery 陣列）。 | |

## 範例：使用 `filter()`

選取所有 `<li>` 元素，然後過濾出 `class="middle"` 的元素，並為其添加 `selected` 類別。

```javascript
$(document).ready(function() {
    $("li").filter(".middle").addClass("selected");
});
```

## 範例：使用 `find()`

在所有 `<p>` 元素中尋找 `<span>` 元素，並為其添加 `selected` 類別。

```javascript
$(document).ready(function() {
    $("p").find("span").addClass("selected");
});
```

## 範例：使用 `siblings()`

選取 `<h2>` 元素的所有同級元素，並設定其 CSS 樣式。

```javascript
$(document).ready(function(){
    $("h2").siblings().css({"color":"red","border":"2px solid red"});
});
```

## 範例：使用 `parents()`

選取 `<span>` 元素的所有祖先元素中，標籤為 `<ul>` 的元素，並設定其 CSS 樣式。

```javascript
$(document).ready(function(){
    $("span").parents("ul").css({"color":"red","border":"2px solid red"});
});
```
