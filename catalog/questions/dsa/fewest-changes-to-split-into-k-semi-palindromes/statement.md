You are given a string `s` and an integer `k`. Cut `s` into exactly `k` pieces. Each piece is a run of consecutive letters, no piece is empty, and the pieces together make up all of `s` in order.

Every piece must become a semi-palindrome, and you may change letters to get there. A piece costs the fewest letter changes that turn it into a semi-palindrome. Return the least total cost over all ways to cut `s`.

A string `t` of length `L` is a semi-palindrome when there is some divisor `d` of `L` with `1 <= d < L` such that every one of the `d` groups below reads the same forwards and backwards. Group `g`, for `g` from `0` to `d - 1`, holds the letters at positions `g`, `g + d`, `g + 2d` and so on, in order. Positions count from `0`. A string of length `1` has no such `d`, so it is never a semi-palindrome.

## Constraints

- `2 <= s.length <= 200`
- `s` contains only lowercase English letters
- `1 <= k` and `2 * k <= s.length`
