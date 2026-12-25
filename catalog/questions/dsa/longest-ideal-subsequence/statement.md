You are given a string `s` and an integer `k`.

Call a string ideal when both of these hold:

- It can be made from `s` by deleting some letters, or none, and keeping the rest in order.
- Every two letters side by side in it are at most `k` places apart in the alphabet.

The alphabet does not wrap around: `a` and `z` are 25 places apart, not 1. A single letter is always ideal.

Return the length of the longest ideal string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `0 <= k <= 25`
- Every character of `s` is a letter from `a` to `z`. Letters may repeat.
