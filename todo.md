# ShareX QR Code Form Changes

## Changes Made

### 1. Word Wrap for Decoded Text
- `txtText.WordWrap = True` in `QRCodeForm.resx`
- `txtText.ScrollBars` changed `Both` → `Vertical` (horizontal scrollbar is dead space when word wrap is on)

### 2. Decoded Text Character Length
- `lblTextLength` label, right-aligned above the textbox: Location (368, 64), Size 200x16, `TextAlign = MiddleRight` — right edge flush with txtText's right edge (568)
- `UpdateTextLength()` in `QRCodeForm.cs` sets `"Length: N"`; called from constructor, `txtText_TextChanged`, `ScanImage`

### 3. Copy Text Button
- `btnCopyText`: Location (16, 560), Size 160x32, Anchor `Bottom, Left` — bottom row under the textbox, mirroring the Copy/Save/Upload image buttons under the QR code
- `btnCopyText_Click` uses `ClipboardHelpers.CopyText(txtText.Text)`
- zh-CN translation added: 复制文本

### 4. Layout / correctness fixes (2026-07-25)
- **`lblTextLength` was created but never added to `Controls`** — it was invisible at runtime; `Controls.Add` added in Designer.cs
- `btnCopyText` moved out of the crowded label row at (160, 60) where it collided with the labels (worse in zh-CN, "文本：" is wider than "Text:")
- `txtText` height 504 → 464 so its bottom edge (552) aligns with pbQRCode's bottom and leaves room for the new bottom button row
- Unique TabIndex (btnCopyText 13, lblTextLength 14) and resx ZOrder values (were duplicated)
- `GenerateQRCode`: text over QR capacity (2952 UTF-8 bytes, e.g. long Brotli-decoded content) no longer reaches the generator / `LoadImage(null)` — the QR area is simply cleared; also guards against null image


### 5. Original line endings preserved (2026-07-26)
- `originalText` field keeps decoded/loaded text as-is (LF intact); the textbox only displays a CRLF-normalized copy (Win32 EDIT control needs CRLF to break lines)
- Copy text / length counter / QR generation / SVG export all use `originalText`, so scanned content round-trips byte-identical; manually editing the textbox makes the edited text the new original
- `lblTextLength` is now positioned in code (AutoSize; same row as `lblText`, right edge follows `txtText.Right`) instead of relying on resx layout entries


### 6. Shift_JIS encoding crash on CJK-only text (2026-07-26)
- Encoding a QR from text that is entirely CJK characters made ZXing pick QR Kanji mode → `Encoding.GetEncoding("Shift_JIS")` → ArgumentException, because .NET (Core) doesn't ship legacy code pages
- Fixed by `Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)` at the top of `Program.Main` (in the .NET 9 shared framework, no extra package needed); also benefits decoding Kanji-mode QR codes


### 7. txtText height taken over by code (2026-07-26)
- Configured Size (552x204) rendered nearly square: with a Bottom anchor, WinForms preserves the design-time bottom margin (607-88-204=315), and under high DPI on localized forms that margin isn't scaled proportionally, inflating the height
- Removed `Bottom` from `txtText.Anchor` (now `Top, Left`); `UpdateTextBoxLayout()` sets the height at runtime from Shown/Resize: bottom edge = 8 logical units above `btnCopyText.Top`
- Tuning rules now: width = first number of `txtText.Size` in resx (x design scale); height in resx is ignored at runtime


### 8. Auto-close-after-copy checkbox (2026-07-26)
- New `cbCloseAfterCopy` checkbox right of `btnCopyText` (Location 184,560, Size 220x32, Anchor `Bottom, Left`), text "Auto close after copy" / zh-CN "复制后自动关闭"
- When checked, `btnCopyText_Click` calls `Close()` right after copying the text
- State persisted in `ApplicationConfig.QRCodeFormAutoCloseAfterCopy`; restored in the constructor, saved on `CheckedChanged` via `SettingManager.SaveApplicationConfigAsync()` (guarded by `isReady` so init doesn't write)


## build
dotnet publish -c Release -r win-x64 --self-contained false ShareX\ShareX.csproj