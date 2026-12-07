# Import Settings (com.hidano.import-settings)

アセットのインポート時に、制作で日常的に使うインポート設定を自動で適用する Editor 拡張です。
パッケージを入れるだけで有効になり、設定は不要です。

## インストール

Package Manager の「Add package from git URL...」に以下を入力します。

```
https://github.com/Hidano-Dev/unity-import-settings.git?path=unity-import-settings/Packages/com.hidano.import-settings
```

バージョンを固定する場合は末尾に `#<タグ名>` を付けます。

## 適用される設定

### AudioClip

| 設定 | 値 | 理由 |
| --- | --- | --- |
| Preload Audio Data | 常に有効 | 初回再生時ではなく、シーン読み込み時（Play モード開始時・ビルドしたアプリの起動時）にまとめて読み込み、再生時の読み込み待ちを無くすため |

- 既定設定に加えて、プラットフォーム別の上書き設定（Override for ...）にも適用します。
- インポートのたびに強制するため、Inspector で無効にしても再インポート時に有効へ戻ります。
- 対象は `Assets/` 以下のアセットのみです（パッケージ内のアセットは対象外）。
- 既にインポート済みの AudioClip は、パッケージ導入時に自動で再インポートされて設定が適用されます。
