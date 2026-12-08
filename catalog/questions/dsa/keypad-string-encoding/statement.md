Given a string of lowercase letters and spaces, return its keypad encoding.

Each letter is typed on a telephone keypad. Key 2 holds a, b, c; key 3 holds d, e, f; key 4 holds g, h, i; key 5 holds j, k, l; key 6 holds m, n, o; key 7 holds p, q, r, s; key 8 holds t, u, v; key 9 holds w, x, y, z. To type a letter, press its key once for each position it has on that key: a is 2, b is 22, c is 222.

Spaces are dropped first, so the letters on either side of a space are next to each other. Put a `#` between the presses of two neighbouring letters that sit on the same key. Letters on different keys get nothing between them.

Return the resulting string. It may be empty if the input holds only spaces.

## Constraints

- `1 <= s.length <= 100000`
- `s` contains only lowercase English letters and spaces.
