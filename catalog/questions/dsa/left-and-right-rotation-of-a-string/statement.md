You are given a string `text` and a positive integer `d`.

Rotate `text` left by `d` positions: the first `d` letters move to the end, keeping their order. Rotate `text` right by `d` positions: the last `d` letters move to the front, keeping their order.

If `d` is larger than the length of the string, keep going around. A full turn brings every letter back to where it started.

Return a list of two strings: the left rotation first, then the right rotation.

## Constraints

- `1 <= length of text <= 100000`
- `text` contains only lowercase English letters
- `1 <= d <= 100000`
