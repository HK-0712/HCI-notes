# 0. jQuery 簡介 (Introduction to jQuery)

## 什麼是 jQuery？

**jQuery** 是一個輕量級的 JavaScript 函式庫，其核心理念是「**寫得更少，做得更多**」（"write less, do more"）。它的主要目的是讓在網站上使用 JavaScript 變得更加容易。

jQuery 將許多需要多行 JavaScript 程式碼才能完成的常見任務，封裝成單行程式碼即可呼叫的方法。它也簡化了許多複雜的 JavaScript 概念，例如 **AJAX 呼叫**和 **DOM 操作**。

### jQuery 函式庫的主要功能

jQuery 函式庫包含以下主要功能：

| 功能類別 | 說明 |
| :--- | :--- |
| **HTML/DOM 操作** | 輕鬆選取、修改和操作 HTML 元素及其內容。 |
| **CSS 操作** | 快速套用、移除或切換元素的 CSS 樣式。 |
| **HTML 事件方法** | 處理使用者在網頁上的各種互動事件。 |
| **效果與動畫** | 建立平滑的視覺效果和動畫。 |
| **AJAX** | 簡化非同步 JavaScript 和 XML（Asynchronous JavaScript and XML）的實作，用於在不重新載入整個頁面的情況下與伺服器交換資料。 |
| **公用程式 (Utilities)** | 提供各種實用的輔助功能。 |

## 如何在網頁中加入 jQuery？

有幾種方式可以在您的網站上開始使用 jQuery：

1.  **下載 jQuery 函式庫：** 從 [jQuery 官方網站](https://jquery.com/) 下載檔案，並在您的 HTML 檔案中引用。
    ```html
    <script src="jquery-1.10.2.min.js"></script>
    ```
2.  **使用 CDN (內容傳遞網路)：** 從內容傳遞網路（如 Google CDN）引用 jQuery 檔案。這通常能提供更快的載入速度。
    ```html
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.10.2/jquery.min.js"></script>
    ```

## jQuery 語法 (Syntax)

jQuery 的基本語法設計用於**選取** HTML 元素並對其執行**動作**。

基本語法結構為：

```javascript
$(selector).action()
```

| 組成部分 | 說明 |
| :--- | :--- |
| **`$` 符號** | 用於定義或存取 jQuery。 |
| **`(selector)`** | 用於「查詢（或尋找）」HTML 元素。 |
| **`.action()`** | 要對選定元素執行的 jQuery 動作/方法。 |

### 語法範例

| 語法 | 說明 |
| :--- | :--- |
| `$(this).hide()` | 隱藏當前元素。 |
| `$("p").hide()` | 隱藏所有 `<p>` 元素。 |
| `$(".test").hide()` | 隱藏所有 `class="test"` 的元素。 |
| `$("#test").hide()` | 隱藏 `id="test"` 的元素。 |

## jQuery 選擇器 (Selectors)

**jQuery 選擇器**允許您選取並操作 HTML 元素。它們用於根據元素的 **ID**、**類別 (Class)**、**類型 (Type)**、**屬性 (Attribute)**、**屬性值**等來「尋找」HTML 元素。

*   jQuery 選擇器基於現有的 **CSS 選擇器**，並額外提供了一些自訂選擇器。
*   所有 jQuery 選擇器都以美元符號和括號開頭：`$()`。

## jQuery 事件 (Events)

網頁可以響應的所有不同**訪客動作**都被稱為**事件**。

常見的事件範例包括：

*   `click` (點擊)
*   `dblclick` (雙擊)
*   `mousedown` (滑鼠按下)
*   `hover` (滑鼠懸停)

### 事件處理範例

以下範例展示了如何使用 jQuery 處理點擊事件：

```javascript
$(document).ready(function(){
    // 當按鈕被點擊時
    $("button").click(function(){
        // 隱藏所有 <p> 元素
        $("p").hide();
    });
});
```

另一個範例，隱藏被點擊的 `<p>` 元素：

```javascript
$("p").click(function(){
    // `$(this)` 指的是當前被點擊的 <p> 元素
    $(this).hide();
});
```
