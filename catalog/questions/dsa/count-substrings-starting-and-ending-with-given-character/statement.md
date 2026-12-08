You get a string `s` and one lowercase letter `c`. Find how many contiguous pieces of `s` begin with `c` and also finish with `c`.

A substring is a run of consecutive characters from `s`. A single character counts as a substring that starts and ends with itself.

Substrings are told apart by where they sit, so two pieces with the same text at different positions count separately. If `c` does not appear in `s`, the answer is 0.

Return the count. The count can be bigger than a 32-bit integer.

## Constraints

- `1 <= s.length <= 10^5`
- `s` and `c` consist only of lowercase English letters.
