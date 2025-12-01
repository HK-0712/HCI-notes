# 7. jQuery AJAX (Asynchronous JavaScript and XML)

jQuery 的 AJAX 功能極大地簡化了在網頁中進行非同步 HTTP 請求的操作，允許在不重新載入整個頁面的情況下與伺服器交換資料。

## 載入簡單資料：`load()` 方法

`load()` 方法是從伺服器載入資料並將返回的 HTML 內容插入到匹配元素中的最簡單方式。

### 語法

```javascript
[selector].load( URL, [data], [callback] );
```

| 參數 | 說明 |
| :--- | :--- |
| **`URL`** | 請求發送到的伺服器端資源的 URL。 |
| **`[data]`** | **可選**。一個物件，其屬性將被序列化為參數傳遞給請求。如果指定了此參數，請求將使用 **POST** 方法；如果省略，則使用 **GET** 方法。 |
| **`[callback]`** | **可選**。在響應資料載入到匹配元素後調用的回呼函式。它接收兩個參數：`responseText`（伺服器返回的響應文字）和 `status`（請求的狀態碼）。 |

### 範例：載入整個檔案

```javascript
$(document).ready(function() {
    $("#driver").click(function(event){
        // 將 result.html 的內容載入到 id="stage" 的元素中
        $('#stage').load('jslib/result.html', function(){
            alert("Loaded"); // 載入完成後執行回呼函式
        });
    });
});
```

### 範例：載入檔案的特定部分

您可以通過在 URL 後面加上選擇器來載入 HTML 檔案的特定部分。

```javascript
// 只載入 result.html 檔案中所有 <li> 元素的內容
$('#stage').load('jslib/result.html li', function(){
    // ...
});
```

### 跨域限制 (CORS Policy)

**重要提示：** 由於瀏覽器的**同源策略 (Same-Origin Policy)**，直接從本地檔案系統（`file://` 協定）使用 `load()` 方法載入檔案可能會被瀏覽器的 CORS 策略阻止。為了讓 AJAX 請求成功，您需要：

1.  將網站上傳到 **Web 伺服器**。
2.  在本地建立一個**本地伺服器**（例如使用 `http-server`）。

## 獲取 JSON 資料：`$.getJSON()` 方法

`$.getJSON()` 是一個簡便的方法，用於通過 **GET** 請求從伺服器獲取 JSON 格式的資料。

### 語法

```javascript
$.getJSON( URL, [data], [callback] );
```

| 參數 | 說明 |
| :--- | :--- |
| **`URL`** | 通過 GET 方法聯繫的伺服器端資源的 URL。 |
| **`[data]`** | **可選**。一個物件，其屬性將作為查詢字串附加到 URL 後面。 |
| **`[callback]`** | **可選**。請求完成時調用的函式。它接收兩個參數：`data`（從 JSON 字串解析而來的資料值）和 `status`（請求的狀態）。 |

### 範例：載入 JSON 物件

假設 `jslib/result.json` 內容為：
```json
{
    "name": "Zara Ali",
    "age": "67",
    "sex": "female"
}
```

使用 `$.getJSON()` 載入並顯示資料：
```javascript
$(document).ready(function() {
    $("#driver").click(function(event){
        $.getJSON('jslib/result.json', function(jd) {
            $('#stage').html('<p> Name: ' + jd.name + '</p>');
            $('#stage').append('<p>Age : ' + jd.age + '</p>');
            $('#stage').append('<p> Sex: ' + jd.sex + '</p>');
        });
    });
});
```

### 範例：載入 JSON 陣列

如果 JSON 資料是陣列格式：
```json
{
    "name": ["Zara Ali", "Ali"],
    "age": ["67", 77],
    "sex": ["female", "male"]
}
```
您需要遍歷陣列來處理資料。

## JSON (JavaScript Object Notation)

**JSON** 是一種輕量級的資料交換格式。它基於 JavaScript 程式語言的一個子集，但獨立於語言。JSON 易於人閱讀和編寫，也易於機器解析和生成。

JSON 的主要結構是：

1.  **物件 (Object)：** 一個無序的「名稱/值」對集合。在各種語言中，它被實現為物件、記錄、結構、字典、雜湊表、鍵控列表或關聯陣列。
2.  **陣列 (Array)：** 一個有序的值列表。在大多數語言中，它被實現為陣列、向量、列表或序列。

JSON 的值可以是：**字串**、**數字**、**物件**、**陣列**、`true`、`false` 或 `null`。

在 AJAX 應用中，JSON 由於其輕量級和易於解析的特性，已成為主流的資料交換格式。
