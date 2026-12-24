You are given two strings, `s` and `t`. Each is a row of keys, typed from left to right into an empty text editor. A letter is added to the end of the text. A `#` is the backspace key: it deletes the last letter still in the editor. If the editor is empty, a `#` does nothing.

<figure data-figure="question"></figure>

Return `true` if both strings leave the same text, and `false` otherwise. Two empty texts are the same.

Stretch goal: solve it in linear time, keeping only a few variables.

## Constraints

- `1 <= s.length, t.length <= 200`
- `s` and `t` contain only lowercase English letters and `#` characters.
