# AutoRetainer（繁中服移植版）

自動收取僱員的探險成果並重新派遣，也可以在多個角色之間自動輪流處理。

這是 [PunishXIV/AutoRetainer](https://github.com/PunishXIV/AutoRetainer) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 自動收取與重派僱員探險
- 多角色模式：自動切換角色輪流處理
- 部隊潛水艇與飛空艇管理
- 自動整理與出售物品

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **AutoRetainer** 並安裝。

## 使用方式

輸入 `/ays` 開啟視窗並啟用，再到傳喚鈴旁使用。

| 指令 | 說明 |
|---|---|
| `/ays` | 開啟視窗（也可以用 `/autoretainer`） |
| `/ays e` | 啟用 |
| `/ays d` | 停用 |
| `/ays multi` | 切換多角色模式 |
| `/ays relog <角色名稱@伺服器>` | 切換到指定角色 |
| `/ays b` | 開啟探險瀏覽器 |
| `/ays shutdown <小時>` | 設定多久後關閉遊戲 |

## 繁中版差異

- 自動把裝備存入收藏櫃的功能無法使用。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：NightmareXIV、kawaii
- 原始 repo：[PunishXIV/AutoRetainer](https://github.com/PunishXIV/AutoRetainer)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [PunishXIV/AutoRetainer](https://github.com/PunishXIV/AutoRetainer) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
