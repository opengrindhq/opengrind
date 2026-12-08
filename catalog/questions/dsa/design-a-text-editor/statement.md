Build a text editor. The text is a single line of lowercase letters, and a cursor sits somewhere in it: before the first letter, after the last one, or between two letters. The cursor starts at the front of empty text.

Implement the class `TextEditor` with these methods. Let "the left side" mean the letters before the cursor.

- `TextEditor()` creates an editor with no text.
- `add_text(text)` inserts `text` at the cursor. Afterwards the cursor sits just after the inserted letters.
- `delete_text(k)` removes up to `k` letters from the left side, the way a backspace key does. It returns how many letters it removed, which can be fewer than `k` when there are not enough.
- `cursor_left(k)` moves the cursor one step left, up to `k` steps. It stops at the front of the text. Then it returns the last `min(10, n)` letters of the left side, in their order in the text, where `n` is the length of the left side after the move.
- `cursor_right(k)` moves the cursor one step right, up to `k` steps. It stops at the end of the text. It returns its result the same way as `cursor_left`.

## Constraints

- `1 <= text.length, k <= 40`
- `text` contains only lowercase English letters.
- At most `2 * 10^4` calls in total are made to `add_text`, `delete_text`, `cursor_left` and `cursor_right`.
