You are given two strings, `s` and `t`. Pick letters from `s`, from left to right, so that they spell `t`. You may skip any letters of `s`.

The picture below shows the first example.

<figure data-figure="question"></figure>

Return how many different ways there are to do it. Two ways are different when they use different positions in `s`, even if the letters look the same. If `t` can't be spelled, return `0`.

The answer fits in a 32-bit signed integer.

## Constraints

- `1 <= s.length, t.length <= 1000`
- `s` and `t` contain only English letters. Uppercase and lowercase letters are different.
