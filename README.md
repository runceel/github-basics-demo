# Todo API — GitHub 基礎セミナー デモ用リポジトリ

GitHub の基本機能を学ぶためのサンプルプロジェクトです。

## プロジェクト概要

シンプルな Todo 管理 API（ASP.NET Core Minimal API）

### API エンドポイント

| メソッド | パス | 説明 |
|---------|------|------|
| GET | `/api/todos` | Todo 一覧取得 |
| GET | `/api/todos/{id}` | Todo 詳細取得 |
| POST | `/api/todos` | Todo 新規作成 |
| PUT | `/api/todos/{id}` | Todo 更新 |
| DELETE | `/api/todos/{id}` | Todo 削除 |

## セットアップ

```bash
# リポジトリをクローン
git clone https://github.com/runceel/github-basics-demo.git
cd github-basics-demo

# ビルド
dotnet build

# テスト実行
dotnet test

# API を起動
dotnet run --project src/TodoApi
```

## GitHub 機能のデモ

このリポジトリには以下の GitHub 機能が事前設定されています：

- **Issue テンプレート** — バグ報告・機能要望
- **PR テンプレート** — 変更内容の記述ガイド
- **GitHub Actions CI** — プルリクエスト時に自動ビルド＆テスト
- **ブランチ保護ルール** — main ブランチへの直接 push を禁止
