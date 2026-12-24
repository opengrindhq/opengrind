You are given a list of single digits and an integer `n`. You may use each digit as often as you like, in any order, to write a number. With the digits `2`, `5` and `6`, for example, you can write `5`, `22` or `652`, but not `3`.

<figure data-figure="question"></figure>

Return how many positive integers written this way are at most `n`. The count can be `0`.

## Constraints

- `1 <= digits.length <= 9`
- Each `digits[i]` is a single digit from `1` to `9`, given as a string.
- All values in `digits` are different, and they are sorted in increasing order.
- `1 <= n <= 10^9`
