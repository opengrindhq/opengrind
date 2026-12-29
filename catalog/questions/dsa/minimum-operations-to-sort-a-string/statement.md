You are given a string `s` of lowercase letters. One fixed move is made on it again and again, until its letters are in alphabetical order. Equal letters stand next to each other in that order.

One move works like this, with positions counted from 0:

1. Find the last position `i`, with `i >= 1`, whose letter is smaller than the letter just before it.
2. Find the last position `j`, with `j >= i`, such that every letter from `i` to `j` is smaller than the letter at `i - 1`.
3. Swap the letters at `i - 1` and `j`.
4. Reverse everything from position `i` to the end.

<figure data-figure="question"></figure>

Return the number of moves until `s` is sorted. It can be very large, so return it modulo `10^9 + 7`. If `s` is already sorted, return 0.

## Constraints

- `1 <= s.length <= 3000`
- `s` has only lowercase letters, `a` to `z`.
