You are given an array `code` of `n` integers and an integer `k`.

Count the pairs of indices `i < j` where `code[i]` equals `code[j]` and `j - i` is at most `k`. Each qualifying pair of indices counts once.

Return that count. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= code.length <= 100000`
- `-10^9 <= code[i] <= 10^9`
- `0 <= k <= 100000`
