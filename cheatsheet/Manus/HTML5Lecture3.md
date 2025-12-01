# 13. HTML5 地理定位 (Geolocation)

**HTML5 Geolocation API** 用於獲取使用者的地理位置。

## 隱私考量

由於地理定位可能會洩露使用者的隱私，因此除非**使用者明確批准**，否則位置資訊是不可用的。瀏覽器會彈出提示詢問使用者是否允許分享位置。

## 獲取使用者位置

### `getCurrentPosition()` 方法

使用 `navigator.geolocation` 物件的 `getCurrentPosition()` 方法來獲取使用者的當前位置。

```javascript
navigator.geolocation.getCurrentPosition(successCallback, errorCallback, options);
```

| 參數 | 說明 |
| :--- | :--- |
| `successCallback` | **必需**。成功獲取位置時執行的函式。它接收一個 `position` 物件作為參數。 |
| `errorCallback` | **可選**。獲取位置失敗時執行的函式。它接收一個 `PositionError` 物件作為參數。 |
| `options` | **可選**。一個物件，用於指定選項，例如超時時間或是否要求高精度。 |

### 位置資料 (Position Data)

成功回呼函式接收的 `position` 物件包含一個 `coords` 屬性，其中包含地理位置資訊：

*   **`coords.latitude`：** 緯度。
*   **`coords.longitude`：** 經度。
*   `coords.accuracy`：位置的精度（以米為單位）。
*   `coords.altitude`：海拔高度（以米為單位）。
*   `coords.speed`：速度（以米/秒為單位）。

### 範例：顯示經緯度

```javascript
function showPosition(position) {
    var lat = position.coords.latitude;
    var lon = position.coords.longitude;

    // 顯示位置
    document.getElementById("demo").innerHTML = "緯度: " + lat +
    "<br>經度: " + lon;
}

function getLocation() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(showPosition);
    } else {
        document.getElementById("demo").innerHTML = "您的瀏覽器不支援地理定位。";
    }
}
```

## 獲取地圖

一旦獲取了經緯度，就可以使用地圖服務（例如 Google Maps 或 OpenStreetMap）的 API 將位置顯示在地圖上。

**步驟：**

1.  獲取 `coords.latitude` 和 `coords.longitude`。
2.  使用這些座標來構建地圖服務的 URL 或 API 呼叫，以在地圖上標記該位置。

**範例：** (通常涉及將經緯度傳遞給地圖 API 的初始化函式)

```javascript
function showMap(position) {
    var lat = position.coords.latitude;
    var lon = position.coords.longitude;

    // 假設這裡呼叫了一個名為 loadMap 的函式，該函式使用經緯度初始化地圖
    // loadMap(lat, lon);
}
```
