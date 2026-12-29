You are given a string `s` of digits. Delete as few characters as you can, so that the left rotation and the right rotation of what is left are the same string. The characters you keep stay in their order.

- The **left rotation** moves the first character to the end: `0120` becomes `1200`.
- The **right rotation** moves the last character to the front: `0120` becomes `0012`.

The picture below shows both rotations of the first example. They differ, so at least one character has to go.

<figure data-figure="question"></figure>

A string of one character always has equal rotations, because rotating it changes nothing.

Return the smallest number of characters to delete. It is 0 when the two rotations of `s` are already the same.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits `0` to `9`
