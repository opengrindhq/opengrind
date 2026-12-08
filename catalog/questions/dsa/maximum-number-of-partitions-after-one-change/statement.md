You are given a lowercase string `s` and a number `k`.

First you may change at most one letter of `s` to a different lowercase letter, or leave `s` as it is.

Then cut the string into pieces, one at a time, until nothing is left. Each time, take the longest prefix of what remains that has at most `k` distinct letters, cut it off as one piece, and continue with the rest in its original order.

Return the largest number of pieces you can get by choosing the change well, or with no change at all.

## Constraints

- `1 <= s.length <= 10,000`
- `s` contains only lowercase English letters.
- `1 <= k <= 26`
