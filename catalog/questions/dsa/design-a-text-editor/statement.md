Build a text editor for one line of text with a cursor. The cursor sits before the first letter, after the last one, or between two letters. The letters before the cursor are its left side.

Implement the `TextEditor` class:

- `TextEditor()` makes an editor with no text.
- `add_text(text)` inserts `text` at the cursor. The cursor ends up just after the inserted letters.
- `delete_text(k)` removes the `k` letters just before the cursor, or the whole left side if it has fewer than `k`. It returns how many letters it removed.
- `cursor_left(k)` moves the cursor `k` letters to the left, or to the front of the text if fewer are there. It then returns the last 10 letters of the left side, in text order. If the left side has fewer than 10 letters, it returns all of them, which can be an empty string.
- `cursor_right(k)` moves the cursor `k` letters to the right, or to the end of the text if fewer are there. It returns the same thing as `cursor_left`, read after the move.

The picture shows the calls of the fourth example. Under each call is the text it adds, or its `k`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= text.length, k <= 40`
- `text` contains only lowercase English letters.
- At most `2 * 10^4` calls in total are made to `add_text`, `delete_text`, `cursor_left` and `cursor_right`.
