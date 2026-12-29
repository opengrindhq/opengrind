You are given a string `s` of lowercase English letters and an integer `n`.

Choose a string `block` of at most `n` letters, and write it `x` times in a row. The result must contain every letter at least as many times as `s` does. The order of the letters doesn't matter.

<figure data-figure="question"></figure>

Return the smallest `x` for which some `block` works.

Every letter of `s` must appear in `block`. There is always an answer, because `n` leaves room for one of each.

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= n <= 10^5`
- `s` contains only lowercase English letters
- `n` is at least the number of different letters in `s`
