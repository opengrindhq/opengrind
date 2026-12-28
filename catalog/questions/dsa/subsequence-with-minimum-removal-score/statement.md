You are given two lowercase strings, `s` and `t`. You may delete any letters of `t`, or none. What is left of `t` must be a subsequence of `s`: you can read it in `s` from left to right, skipping letters but never changing their order.

Positions in `t` start at 0. The score depends only on the first and last letters you delete:

- If you delete nothing, the score is 0.
- Otherwise, let `left` be the smallest deleted position in `t` and `right` the largest. The score is `right - left + 1`.

So a letter you keep between two deleted ones still counts. If you delete every letter, the empty string that is left is a subsequence of any `s`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

Return the smallest score you can get.

## Constraints

- `1 <= s.length, t.length <= 10^5`
- `s` and `t` contain only lowercase English letters
