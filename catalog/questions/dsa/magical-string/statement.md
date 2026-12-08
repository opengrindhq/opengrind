Consider an endless string made only of the digits `1` and `2`. It starts with `1`, `2`, `2`, and it describes itself.

Cut the string into blocks of equal digits, one block after another. Because the digits change at every block edge, the blocks alternate between `1`s and `2`s. Count the digits in each block. Those counts, read in order, spell the string again.

For example, the first blocks are `1`, then `22`, then `11`, and their counts start `1`, `2`, `2`, which are the first three digits of the string.

Given an integer `n`, return how many `1`s appear among the first `n` digits of the string.

## Constraints

- `1 <= n <= 10^5`
