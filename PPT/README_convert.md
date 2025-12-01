# Convert PPTX to PDF - 使用說明（繁體中文）

此資料夾包含範例腳本，用來將 `PPT` 資料夾中所有 `.pptx` 檔案匯出成 `.pdf`。

兩種方法：
- 1) PowerShell（COM，自動化 PowerPoint）
- 2) Python（pywin32，COM 自動化）
- 3) LibreOffice（命令列，若無安裝 PowerPoint）

---

1) PowerShell（推薦在 Windows 上執行）

使用 `convert-pptx-to-pdf.ps1`：

範例用法（在 `PPT` 資料夾中執行或指定路徑）：

```powershell
# 若尚未允許執行腳本
Set-ExecutionPolicy RemoteSigned -Scope CurrentUser -Force

# 在目前資料夾直接執行（預設為本工作區 PPT 資料夾）
.\convert-pptx-to-pdf.ps1

# 或指定資料夾與輸出資料夾
.\convert-pptx-to-pdf.ps1 -SourceFolder "C:\Users\user\Desktop\HCI notes\PPT" -OutFolder "C:\Users\user\Desktop\HCI notes\PPT\pdfs"

# 使用 -Recurse 參數來遞迴所有子資料夾
.\convert-pptx-to-pdf.ps1 -SourceFolder "C:\Users\user\Desktop\HCI notes\PPT" -Recurse -OutFolder "C:\...\pdfs"
```

注意：PowerPoint 必須安裝在系統上，若沒有則會出錯。

---

2) Python（pywin32）

說明：使用 `convert-pptx-to-pdf.py`，依賴 pywin32。

先安裝 pywin32：

```powershell
pip install pywin32
```

執行：

```powershell
python convert-pptx-to-pdf.py --src "C:\Users\user\Desktop\HCI notes\PPT" --out "C:\path\to\out" --recurse
```

相同限制：PowerPoint 必須安裝在系統上。

---

3) LibreOffice（不需 PowerPoint）

若您的系統沒有安裝 PowerPoint，可以使用 LibreOffice 的 `soffice` 命令列工具（需事先安裝 LibreOffice）：

```powershell
# 假設 LibreOffice 已安裝並將 soffice 加入 PATH
soffice --headless --convert-to pdf --outdir "C:\Users\user\Desktop\HCI notes\PPT\pdfs" "C:\Users\user\Desktop\HCI notes\PPT\*.pptx"

# 或遞迴子資料夾（PowerShell glob 支援）
Get-ChildItem -Path "C:\Users\user\Desktop\HCI notes\PPT" -Filter *.pptx -Recurse | ForEach-Object { soffice --headless --convert-to pdf --outdir "C:\Users\user\Desktop\HCI notes\PPT\pdfs" $_.FullName }
```

優點：不需要安裝 Microsoft Office，比較適合車用伺服器或自動化環境。

---

若您希望我把腳本改成：
- 使用 `type=number` 的單價欄位（在 HTML 範例中）
- 為 PDF 檔名加上時間戳或原始資料夾路徑
- 某些文件轉檔失敗後重試或記錄 log

請告訴我您想要哪種修正，我會直接幫您修改腳本並補上範例。謝謝！
