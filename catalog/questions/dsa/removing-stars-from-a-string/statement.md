You get a string `s` of lowercase letters and stars (`*`).

Handle the stars from left to right. Each star cancels itself and the nearest letter to its left that is still there. A letter can be cancelled only once.

Return the letters that are left, in their original order. The answer may be empty.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s` holds only lowercase English letters and `*`.
- Every star has a letter left to cancel when its turn comes.
