Every lowercase letter has a character code, a number: `a` is 97, `b` is 98, and so on up to `z`, which is 122.

Take every two letters that stand side by side in a string `s`. The gap between them is the absolute difference of their codes, so it is never negative.

Return the score of `s`: the sum of all these gaps.

<figure data-figure="question"></figure>

## Constraints

- `2 <= s.length <= 100`
- `s` contains only lowercase English letters.
