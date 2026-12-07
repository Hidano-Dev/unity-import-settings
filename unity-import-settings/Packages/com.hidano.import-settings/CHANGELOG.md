# 変更履歴

このプロジェクトに対する主な変更はこのファイルに記録されます。

フォーマットは [Keep a Changelog](https://keepachangelog.com/ja/1.1.0/) に基づき、
[セマンティック バージョニング](https://semver.org/lang/ja/) に準拠しています。

## [0.1.0] - 2026-12-07

### 追加

- 初回リリース
- AudioClip のインポート時に Preload Audio Data を強制的に有効化する `AudioPreloadPostprocessor` を追加
  - 初回再生時ではなく、シーン読み込み時（Play モード開始時・ビルドしたアプリの起動時）にまとめて読み込まれるようになる
  - 既定設定に加えて、プラットフォーム別の上書き設定（Override for ...）にも適用する
  - 対象は `Assets/` 以下のアセットのみ
