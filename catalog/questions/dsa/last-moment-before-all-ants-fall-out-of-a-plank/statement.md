A plank lies along a line, with its ends at positions 0 and `n`. Some ants stand on it at whole-number positions. Every ant walks at one unit per second, either towards the left end or towards the right end.

`left` lists the starting positions of the ants walking left, and `right` those of the ants walking right. No two ants start at the same position.

When two ants meet, both turn around at once and walk back at the same speed. Two ants can meet halfway between two whole-number positions.

An ant falls off when it reaches an end. An ant that starts on the end it faces falls at second 0.

<figure data-figure="question"></figure>

Return the second at which the last ant falls.

## Constraints

- `1 <= n <= 10^4`
- `0 <= left.length, right.length <= n + 1`
- `1 <= left.length + right.length <= n + 1`
- `0 <= left[i], right[i] <= n`
- Every position appears at most once across `left` and `right`.
