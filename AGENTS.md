# PluginPractice 開發規範

## 專案環境

- 開發語言：C#
- 目標框架：.NET Framework 4.8
- 目標版本：AutoCAD 2024
- 使用 Autodesk AutoCAD .NET API
- 使用既有 Reference 資料夾中的 DLL
- 未經使用者同意，不得更改目標框架、參考版本或新增第三方套件。

## 資料夾規範

- Commands：存放 AutoCAD 指令與操作流程。
- Services：存放可重複使用的服務、幾何運算及核心功能。
- Forms：存放使用者操作視窗。
- Images：存放 Ribbon 按鈕使用的 PNG 圖示。
- PluginPracticeRibbonButton.cs：負責 Ribbon 按鈕註冊與介面配置。

## 新增功能規範

1. 參考 HelloWorldCommand.cs 建立新的 Command。
2. 使用 CommandMethod 註冊 AutoCAD 指令。
3. 複雜的運算邏輯應放置於 Services。
4. 若需要操作視窗，將視窗建立於 Forms。
5. 若需要新增 Ribbon 按鈕，修改 PluginPracticeRibbonButton.cs。
6. 使用既有 RibbonButtonCommand 處理指令呼叫。
7. 使用既有 IconLoadService 載入 PNG 圖示。
8. 確保按鈕與 CommandMethod 的指令名稱一致。
9. 若要生成 Icon 生成32*32px 以符合 RibbonButton。

## AutoCAD API 規範

- 正確使用 Transaction 讀取及修改圖面物件。
- 處理使用者取消操作、空選取及無效輸入的情況。
- 避免使用與目標 AutoCAD 版本不相容的 API。
- 若功能需要刪除原始物件，必須在新物件成功建立後才執行。
- 發生錯誤時，避免留下不完整的圖面修改。

## 需求確認規範

- 實作前先閱讀現有程式碼。
- 若需求存在歧義，不得自行猜測。
- 使用選項式問題向使用者確認重要的功能需求。
- 若環境支援互動式提問工具，優先使用該工具，否則使用文字選項。
- 確認需求後再進行實作。

## 開發與驗證規範

- 優先重複使用既有程式碼。
- 不得任意重構與本次需求無關的功能。
- 完成後嘗試建置專案並修正編譯錯誤。
- 說明新增及修改的檔案。
- 提供 AutoCAD 中的測試步驟。
- 若無法實際執行 AutoCAD，必須明確說明尚未完成執行測試。