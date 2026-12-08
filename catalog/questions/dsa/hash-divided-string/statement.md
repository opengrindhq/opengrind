You are given a string `s` and an integer `k`. The length of `s` is a multiple of `k`.

Cut `s` into consecutive blocks of `k` letters each, so there are `s.length / k` blocks. Give each letter a value: `a` is 0, `b` is 1, and so on up to `z` is 25. For each block, from the first block to the last, add up the values of its letters, take that sum modulo 26, and turn the result back into a letter using the same numbering. Those letters, one per block and in block order, form the answer.

Return the answer.

## Constraints

- `1 <= k <= 100`
- `k <= s.length <= 1000`
- `s.length` is a multiple of `k`
- `s` contains only lowercase English letters
