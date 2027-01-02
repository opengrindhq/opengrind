Given a string `s` of lowercase letters and spaces, return the keys pressed to type it on a phone keypad.

The letters sit on eight keys: 2 has `abc`, 3 has `def`, 4 has `ghi`, 5 has `jkl`, 6 has `mno`, 7 has `pqrs`, 8 has `tuv` and 9 has `wxyz`.

To type a letter, press its key once if it is the first letter on that key, twice if it is the second, and so on. So `a` is `2`, `b` is `22` and `c` is `222`.

<figure data-figure="question"></figure>

Two more rules:

- **Spaces are dropped first.** The letters on either side of a space are then neighbours.
- **Put a `#` between two neighbouring letters that sit on the same key.** Letters on different keys get nothing between them.

Return the presses in order as one string. If `s` holds only spaces, return an empty string.

## Constraints

- `1 <= s.length <= 100000`
- `s` contains only the lowercase letters `a` to `z` and spaces.
