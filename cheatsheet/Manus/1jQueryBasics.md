# 1. jQuery 基礎 (jQuery Basics)

雖然 jQuery 是一個 JavaScript 函式庫，但理解 JavaScript 的基本資料類型和概念對於有效使用 jQuery 至關重要。

## JavaScript 基本資料類型

### 字串 (String)

字串用於儲存文字資料，可以使用單引號或雙引號定義。

| 範例 | 說明 |
| :--- | :--- |
| `"This is JavaScript String"` | 雙引號字串 |
| `'This is JavaScript String'` | 單引號字串 |
| `'This is "really" a JavaScript String'` | 單引號中包含雙引號 |
| `"This is 'really' a JavaScript String"` | 雙引號中包含單引號 |

### 數字 (Numbers)

數字可以是整數或浮點數。

| 範例 | 說明 |
| :--- | :--- |
| `5350` | 整數 |
| `120.27` | 浮點數 |
| `0.26` | 浮點數 |

### 布林值 (Boolean)

布林值只有兩個狀態：`true` 或 `false`。在 JavaScript 中，某些值會被視為「假值」（Falsy），其他則為「真值」（Truthy）。

| 值 | 布林結果 | 說明 |
| :--- | :--- | :--- |
| `true` | `true` | 真值 |
| `false` | `false` | 假值 |
| `0` | `false` | 數字零是假值 |
| `1` | `true` | 非零數字是真值 |
| `""` | `false` | 空字串是假值 |
| `"hello"` | `true` | 非空字串是真值 |

### 物件 (Objects)

物件是鍵值對的集合，用於儲存結構化的資料。

```javascript
var emp = {
    name: "Zara",
    age: 10
};
```

**存取與設定屬性：**

您可以使用**點記法**（Dot Notation）來讀取和寫入物件的屬性。

```javascript
// 讀取物件屬性
emp.name   // ==> "Zara"
emp.age    // ==> 10

// 設定物件屬性
emp.name = "Daisy" // <== "Daisy"
emp.age = 20       // <== 20
```

### 陣列 (Arrays)

陣列用於儲存有序的元素集合。

```javascript
var x = []; // 空陣列
var y = [1, 2, 3, 4, 5]; // 包含數字的陣列
```

可以使用 `for` 迴圈和 `length` 屬性來遍歷陣列：

```javascript
var x = [1, 2, 3, 4, 5];
for (var i = 0; i < x.length; i++) {
    // 對 x[i] 執行操作
}
```

## 函式 (Functions)

函式是執行特定任務的程式碼區塊。

### 命名函式 (Named Function)

```javascript
function named(){
    // 執行程式碼
}
```

### 匿名函式/函式表達式 (Anonymous Function/Function Expression)

```javascript
var handler = function (){
    // 執行程式碼
}
```

jQuery 中常見的用法是將匿名函式作為回呼函式傳遞：

```javascript
$(document).ready(function(){
    // 當 DOM 準備好時執行程式碼
});
```

### 參數 (Arguments)

在函式內部，可以使用特殊的 `arguments` 物件來存取傳遞給函式的所有參數，即使這些參數沒有在函式定義中明確命名。`arguments.length` 可以獲取傳遞的參數數量。

```javascript
function func(x){
    console.log(typeof x, arguments.length);
}

func();             // ==> "undefined", 0
func(1);            // ==> "number", 1
func("1", "2", "3"); // ==> "string", 3
```

`arguments.callee` 屬性在過去用於指向當前正在執行的函式本身（但此屬性在現代 JavaScript 中已不推薦使用）。

```javascript
function func() {
    return arguments.callee; // ==> func
}
```

## 執行環境 (Context)

`this` 關鍵字指向函式執行時的上下文物件。在 jQuery 中，`this` 的指向會根據其被呼叫的方式而變化：

| 程式碼區塊 | `this` 的指向 | 說明 |
| :--- | :--- | :--- |
| `$(document).ready(function() { ... });` | `window.document` | 在文件準備好時執行的函式中，`this` 指向文件物件。 |
| `$("div").click(function() { ... });` | `div` DOM 元素 | 在事件處理函式中，`this` 指向觸發事件的 DOM 元素。 |

## 內建函式與方法 (Built-in Functions and Methods)

JavaScript 提供了許多內建的字串和陣列方法，這些方法在 jQuery 開發中也經常使用。

| 方法 | 適用類型 | 說明 |
| :--- | :--- | :--- |
| `charAt()` | 字串 | 返回指定索引處的字元。 |
| `concat()` | 字串 | 組合兩個字串並返回一個新字串。 |
| `forEach()` | 陣列 | 對陣列中的每個元素呼叫一個函式。 |
| `indexOf()` | 字串 | 返回指定值在呼叫字串物件中第一次出現的索引，如果未找到則返回 `-1`。 |
| `length` | 字串/陣列 | 返回字串的長度或陣列的元素數量（作為屬性而非方法）。 |
| `pop()` | 陣列 | 移除陣列的最後一個元素並返回該元素。 |
| `push()` | 陣列 | 向陣列末尾添加一個或多個元素，並返回陣列的新長度。 |
| `reverse()` | 陣列 | 反轉陣列中元素的順序。 |
| `sort()` | 陣列 | 對陣列的元素進行排序。 |
| `substr()` | 字串 | 返回從指定位置開始，指定數量字元的子字串。 |
| `toLowerCase()` | 字串 | 將呼叫字串值轉換為小寫。 |
| `toString()` | 數字/其他 | 返回數字或其他值的字串表示。 |
| `toUpperCase()` | 字串 | 將呼叫字串值轉換為大寫。 |
