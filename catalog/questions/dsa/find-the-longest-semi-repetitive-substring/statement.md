A digit string `s` is made only of the digits 0 to 9.

Look at every position `k` where the digit at `k` equals the digit right after it, at `k + 1`. Each such place is a repeat. A string is semi-repetitive when it has at most one repeat. Two repeats in a row, such as three equal digits side by side, count as two.

Find how long the longest semi-repetitive piece of `s` can be. A piece is a run of characters that sit next to each other inside `s`.

## Constraints

- `1 <= s.length <= 50`
- `s` contains only the digits `0` to `9`
