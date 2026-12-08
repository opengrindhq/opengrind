You are given `strings`, a list of distinct binary strings. Each string has the same length, and every character is `0` or `1`. Position `c` of a string is the character at index `c`.

Choose a set of positions to check. Two strings are told apart by the chosen positions when they differ at one of them. The chosen set works when every pair of strings is told apart.

Return the smallest number of positions in a set that works (just the count, not the positions).

## Constraints

- `3 <= strings.length <= 10`
- `2 <= strings[i].length <= 100`
- every string has only the characters `0` and `1`
- all strings are distinct, and all have the same length
