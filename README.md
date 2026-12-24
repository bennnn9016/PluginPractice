# PluginPractice

AutoCAD 外掛開發模板，提供基礎專案架構、Ribbon 按鈕、指令註冊及圖示載入功能。
適合搭配 AI 進行 Vibe Coding 外掛開發。

## 直接使用

### 1. 下載專案

1. 透過 Git Clone 下載專案，或直接點選 GitHub 上的 **Code → Download ZIP**。

### 2. 建置專案

1. 使用 Visual Studio 開啟 `PluginPractice.sln`。
2. 編譯，並確認成功產生 `PluginPractice\bin\Debug\net4.8\PluginPractice.dll`。

### 3. 載入外掛

1. 啟動 AutoCAD，在指令列輸入 `NETLOAD`，並選擇 `PluginPractice\bin\Debug\net4.8\PluginPractice.dll`。
2. 在 Ribbon 的 **PluginPractice** 分頁點選 **HelloWorld**，或直接於指令列輸入 `HELLOWORLD`。

## Vibe Coding 開發

### 1. 下載專案

1. 透過 Git Clone 下載專案，或直接點選 GitHub 上的 **Code → Download ZIP**。

### 2. 開始 Vibe Coding

1. 用 AI 工具（Codex、Claude）開啟專案。
2. 使用自然語言描述想要開發的外掛功能，包含操作流程、輸入參數及預期結果。
3. 確認專案成功產生 DLL。


### 3. 載入外掛

1. 啟動 AutoCAD，並透過 `NETLOAD` 載入新版 DLL。
2. 在 Ribbon 的 **PluginPractice** 分頁點選功能，或直接於指令列輸入功能。

## Prompt 範例

```text
我現在想要開發一個 AutoCAD 外掛的新功能，需要生成按鈕並且生成一個 ICON 給他，功能如下：

我想要可以去多選 AutoCAD 上面的聚合線，然後就會跳出一個視窗可以給我輸入牆的厚度，之後把那些線變成乾淨的牆，最後把原本選的線刪除。

如果遇到問題，請提出來問我，不要自己盲猜。
```