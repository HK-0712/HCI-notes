# 9. C# 程式設計 (C# Programming)

**注意：** 由於提供的 PDF 檔案 `C#01Programming.pdf` 內容未知，本文件將根據常見的 C# 程式設計入門知識和標題推測來生成。

## 什麼是 C#？

**C#** (C Sharp) 是一種現代的、物件導向的程式語言，由微軟開發，作為其 .NET 框架的一部分。它結合了 C++ 的強大功能和 Java 的簡潔性，旨在成為一種簡單、通用、類型安全且物件導向的語言。

### C# 的主要特性

1.  **物件導向 (Object-Oriented)：** C# 完全支援物件導向程式設計（OOP）的四大原則：**封裝 (Encapsulation)**、**繼承 (Inheritance)**、**多型 (Polymorphism)** 和**抽象 (Abstraction)**。
2.  **類型安全 (Type-Safe)：** C# 是一種強類型語言，所有操作都在類型安全的環境中執行，有助於在編譯時捕獲錯誤。
3.  **現代化：** 支援泛型 (Generics)、LINQ (Language Integrated Query)、非同步程式設計 (Async/Await) 等現代程式設計功能。
4.  **跨平台：** 隨著 .NET Core 和 .NET 的發展，C# 程式現在可以在 Windows、Linux 和 macOS 等多個平台上運行。
5.  **自動記憶體管理：** 使用**垃圾回收器 (Garbage Collector)** 自動管理記憶體，開發者無需手動釋放記憶體。

## C# 程式的基本結構

一個基本的 C# 程式通常包含以下結構：

```csharp
using System; // 引入命名空間

namespace HelloWorld
{
    class Program // 類別定義
    {
        static void Main(string[] args) // 主方法 (程式進入點)
        {
            // 程式碼邏輯
            Console.WriteLine("Hello, World!");
        }
    }
}
```

| 結構組成 | 說明 |
| :--- | :--- |
| `using` 關鍵字 | 用於引入命名空間 (Namespace)，允許使用該命名空間中的類別。 |
| `namespace` | 用於組織程式碼，避免命名衝突。 |
| `class` | 類別是物件導向程式設計的基本建構塊，包含資料（欄位）和方法（函式）。 |
| `Main()` 方法 | 程式的進入點，程式執行時從這裡開始。 |
| `Console.WriteLine()` | 屬於 `System` 命名空間的 `Console` 類別的方法，用於向控制台輸出文字。 |

## 變數與資料類型

C# 是一種靜態類型語言，變數在使用前必須聲明其類型。

### 常見的內建資料類型

| 類型 | 說明 | 範例 |
| :--- | :--- | :--- |
| `int` | 整數（32 位元） | `int age = 30;` |
| `double` | 雙精度浮點數 | `double price = 19.99;` |
| `bool` | 布林值（`true` 或 `false`） | `bool isStudent = true;` |
| `char` | 單一 Unicode 字元 | `char initial = 'A';` |
| `string` | 字元序列（物件類型） | `string name = "Manus";` |
| `decimal` | 用於財務計算的高精度小數 | `decimal salary = 50000.50m;` |

## 控制流程

C# 使用常見的控制流程語句來控制程式的執行順序。

### 條件語句

*   **`if...else if...else`：** 根據條件執行不同的程式碼區塊。
*   **`switch`：** 根據表達式的值選擇多個執行路徑之一。

### 迴圈語句

*   **`for` 迴圈：** 重複執行程式碼區塊指定的次數。
*   **`while` 迴圈：** 只要給定的條件為 `true`，就重複執行程式碼區塊。
*   **`do...while` 迴圈：** 至少執行一次程式碼區塊，然後在條件為 `true` 時重複執行。
*   **`foreach` 迴圈：** 用於遍歷集合（如陣列或列表）中的元素。

## 陣列 (Arrays)

陣列是儲存相同類型元素的固定大小的序列。

```csharp
// 聲明並初始化一個整數陣列
int[] numbers = new int[5] { 10, 20, 30, 40, 50 };

// 存取陣列元素
int firstElement = numbers[0]; // 10
```

## 函式/方法 (Functions/Methods)

方法是包含一系列語句的程式碼區塊，用於執行特定操作。

```csharp
// 靜態方法
public static int Add(int a, int b)
{
    return a + b;
}

// 呼叫方法
int result = Add(5, 3); // result = 8
```

## 物件導向程式設計 (OOP) 基礎

C# 的核心是 OOP。

### 類別與物件

*   **類別 (Class)：** 藍圖或模板，用於創建物件。
*   **物件 (Object)：** 類別的實例。

```csharp
public class Dog
{
    // 欄位 (Field)
    public string Name;

    // 建構函式 (Constructor)
    public Dog(string name)
    {
        Name = name;
    }

    // 方法 (Method)
    public void Bark()
    {
        Console.WriteLine($"{Name} is barking!");
    }
}

// 創建物件
Dog myDog = new Dog("Buddy");
myDog.Bark(); // 輸出: Buddy is barking!
```

### 屬性 (Properties)

屬性提供了一種靈活的機制來讀取、寫入或計算類別的私有欄位。

```csharp
public class Person
{
    // 自動實作屬性 (Auto-Implemented Property)
    public int Age { get; set; }
}
```
