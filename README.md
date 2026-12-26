# HokuyoManager2

北陽電機の2D LiDARを複数台使い、来場者の動きに反応する展示向けに検出座標を配信するUnityアプリケーションです。各センサーの計測点を共通の座標系に変換し、DBSCANで点群をグループ化して、各グループの重心をOSCで送信します。

[韓国語版・センサーのIP設定手順（画像付き）](README.ko.md) · [OSCメッセージ仕様](#oscメッセージ仕様)

[デモ動画（仮想LiDAR・20秒）](Docs/demo.mp4)

## 開発の背景

韓国の和順郡立雲住寺文化館で、2台のセンサーを使う体験型展示を担当したことをきっかけに、従来のHokuyoManagerを複数台に対応させました。センサーの向きや設置位置が異なっていても、映像側では一つの検出領域として扱えるようにしました。

たとえば床面投影では、センサーごとの位置合わせや壁からの反射の除外を現地で行い、映像アプリケーションには演出に使う座標だけを渡せます。送信するのは計測点の**重心**です。人数の推定や、同じ人物をフレーム間で追跡する機能はありません。

## 動作環境と起動方法

| 項目 | 内容 |
| --- | --- |
| 開発環境 | Unity 2022.3.62f3、Git（パッケージの取得に使用） |
| 開発時に使用した機種 | 北陽電機 UST-10LX（Ethernet接続） |
| 受信側 | OSCをUDPで受信できるアプリケーション |
| 起動シーン | `Assets/Scenes/HokuyoManager.unity` |

1. `git clone https://github.com/gsm9678/HokuyoManager2.git` でプロジェクトを取得します。
2. Unity Hubでプロジェクトのルートフォルダーを追加し、上記のバージョンで開きます。
3. パッケージの読み込みが完了したら、起動シーンを開いて再生します。
4. 初期設定では仮想センサー2台と来場者3人のシミュレーションが始まります。実機は不要です。

## 仮想LiDARで試す

![仮想センサー2台の検出結果](Docs/demo.png)

- マップ上でドラッグすると、1人分の動きをマウスで操作できます。離すと自動移動に戻ります。**F2** でノイズの有無を切り替えられます。
- 左右の仮想センサーはそれぞれの位置から見える円弧をサンプリングします。実測データの再生や実機の精度を再現するものではありません。灰色は未分類の点、色付きの点は各クラスタ、赤い印は重心です。来場者が接近すると、複数人が1つのクラスタになることがあります。
- **Hokuyo IP Address** に `demo-left` または `demo-right` を入力し、**Connect** を押すと仮想入力を追加できます。初期値は左が X = −350・回転 0°、右が X = 350・回転 180°、両方とも Y = 0・倍率 10・反転なしです。倍率、反転、回転、平行移動、除外領域、DBSCAN、OSCは実機と同じ処理を使います。回転 0°・反転なしではセンサーの (x, y) を (y, −x) に変換します。
- **Tools → Hokuyo → Run regression checks** で境界点の重複集計、入力順の反転、ノイズ、空入力などを確認できます。実装は [VirtualLidar.cs](Assets/Script/Sensing/VirtualLidar.cs) と [HokuyoChecks.cs](Assets/Script/Editor/HokuyoChecks.cs) を参照してください。

## 現地でのセットアップ

### 1. センサーを接続する

- [URG Benri](https://sourceforge.net/projects/urgbenri/) でセンサーのIPアドレスを確認します。各センサーに異なるIPアドレスを割り当て、PCから通信できるようにします。
- センサー設定で **Create** を押し、**Hokuyo IP Address** に接続先を入力して **Connect** を押します。2台目以降も同じ手順で追加します。
- 実機だけで運用する場合は仮想センサーを削除してください。入力元を変更した後は **Connect** を押してください。

### 2. 複数台の座標を合わせる

1. **X Size / Y Size** で検出領域を実際の投影範囲より少し広めに設定します。
2. 2台の計測範囲が重なる場所に目印を置き、センサーごとに **Zoom In/Out**、**X Position / Y Position**、**Rotate Camera**、**X Flip / Y Flip** を調整します。
3. 目印を中央から端へ移動し、どちらの位置でも計測点が重なることを確認します。端でずれる場合は回転角と倍率を見直します。
4. 壁などが入らないように検出領域を絞ります。柱など、領域内で常に反応する場所には除外領域を作成し、サイズと位置を指定します。

### 3. 点群のまとまり方を調整する

| 設定 | 意味 | 調整の目安 |
| --- | --- | --- |
| Epsilon | 近傍とみなす距離の上限 | 離れた対象が一つにまとまる場合は小さくします。 |
| Min Point | コア点の判定に必要な近傍点数（自身を含む） | 少数の反射点が誤検出される場合は大きくします。 |

まず無人時の誤検出を確認し、次に1人でセンサーの境界を横切り、最後に2人が近づいたときの反応を確認します。

### 4. OSCの送信先を設定する

| 設定 | 同じPCで受信する場合の例 |
| --- | --- |
| OSC IP Address | `127.0.0.1` |
| OSC Port | `7000` |
| OSC Address | `Down`（先頭の `/` は不要） |
| Max Send Signal | `30`（1回の更新で送る重心の最大数） |

別のPCで受信する場合は、そのPCのIPアドレスを指定します。接続中はIPアドレスとポートの編集が即時に反映されます。**Disconnect** は選択中の送信先だけを停止します。接続状態は保存されず、次回起動時には登録済みの送信先が有効になります。**Save** で設定を保存します。

設定の保存先は `Application.dataPath/database.json` です。Unity Editorでは `Assets/database.json` を使用します。初回起動時は保存済みの接続先や検出範囲が設置環境と一致するか確認してください。

## OSCメッセージ仕様

`OSC Address` を `Down` に設定した場合の例です。検出領域の横幅が0以外のとき、各送信先に `Start` → `Data`（0件以上）→ `End` の順で送信します。末尾の空文字列も引数に含まれます。

| アドレス | 引数の型 | 内容 |
| --- | --- | --- |
| `/Down/Start` | float, float, string | 検出領域の幅、高さ、空文字列 |
| `/Down/Data` | float, float, string | 重心のX座標、Y座標、空文字列 |
| `/Down/End` | int, string | `1`、空文字列 |
| `/Down/Quit` | int, string | `1`、空文字列（アプリケーション終了時） |

**受信例**　幅1,000、高さ600の領域で2点を検出し、次の更新で検出がなくなった場合

```text
/Down/Start  1000.0  600.0  ""
/Down/Data   -250.0   80.0  ""
/Down/Data    120.0  -45.0  ""
/Down/End       1           ""

/Down/Start  1000.0  600.0  ""
/Down/End       1           ""
```

- 座標の原点は検出領域の中央です。幅を `W`、高さを `H` とすると、検出範囲は `-W/2 < x < W/2`、`-H/2 < y < H/2` です。0〜1に変換する場合は `u = x / W + 0.5`、`v = y / H + 0.5` を使います（幅・高さがともに正の場合）。
- 受信側では `Start` で一時リストを空にし、`Data` を追加して `End` で表示内容を更新します。0件の場合も空のリストで更新すると、前回の反応が残りません。
- `Max Send Signal` が0の場合は `Data` を送信しません。送信順は追跡IDとして利用できません。UDPの欠落に備え、一定時間受信しなければ表示を消す処理も推奨します。

## 主な実装

| 処理 | ソースコード |
| --- | --- |
| センサーの管理 | [SensorManager.cs](Assets/Script/Sensing/SensorManager.cs) |
| 座標変換・検出範囲の判定・除外処理 | [SensorPointUpdater.cs](Assets/Script/Sensing/SensorPointUpdater.cs) |
| 点群の統合と重心の算出 | [ClusterManager.cs](Assets/Script/Sensing/ClusterManager.cs) · [DBSCAN.cs](Assets/Script/Sensing/DBSCAN.cs) |
| OSCの送信順とメッセージの生成 | [OSCSendSquence.cs](Assets/Script/OSC/OSCSendSquence.cs) · [OSCManager.cs](Assets/Script/OSC/OSCManager.cs) |
| 設定の読み込み・保存 | [DataManager.cs](Assets/Script/DataFormat/DataManager.cs) |
