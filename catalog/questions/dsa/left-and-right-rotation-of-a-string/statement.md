You are given a string `text` and a positive integer `d`.

Rotating `text` left by one position moves its first letter to the end. Rotating it right by one position moves its last letter to the front. Rotating by `d` positions does that `d` times, and `d` can be larger than the length of the string.

Return a list of two strings: `text` rotated left by `d` positions, then `text` rotated right by `d` positions. Both rotations start from the original `text`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= length of text <= 100000`
- `text` contains only lowercase English letters
- `1 <= d <= 100000`
