An endless string is made only of the digits `1` and `2`. It starts with `1`, `2`, `2`, and it describes itself.

Cut the string into blocks of equal digits, each block as long as it can be. The blocks alternate: `1`s, then `2`s, then `1`s, and so on. Write down the length of each block, in order. Those lengths spell the same string again.

The picture below shows the first ten digits. Their blocks are `1`, `22`, `11`, `2`, `1`, `22`, `1`, and the lengths `1`, `2`, `2`, `1`, `1`, `2`, `1` are the string's own first seven digits.

<figure data-figure="question"></figure>

Given an integer `n`, return how many `1`s are among the first `n` digits of the string.

## Constraints

- `1 <= n <= 10^5`
