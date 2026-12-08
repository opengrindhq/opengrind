You are given a list of single digits. The digits are sorted in increasing order and none of them repeats. You may use each digit as often as you like, in any order, to write a number. With the digits `2`, `5` and `6`, for example, you can write `5`, `22` or `652`, but you cannot write `3`.

Count the numbers you can write this way that are at most `n`. Only positive whole numbers count, so `0` is never included.

Return that count.

## Constraints

- `1 <= digits.length <= 9`
- Each `digits[i]` is a single digit from `1` to `9`.
- All values in `digits` are different, and `digits` is sorted in increasing order.
- `1 <= n <= 10^9`
