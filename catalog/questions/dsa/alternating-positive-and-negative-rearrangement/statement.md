You are given `arr`, a list of integers. Some may be negative. The others are zero or positive, and zero counts as non-negative.

Rearrange the values so that non-negative and negative values alternate for as long as both kinds last. If one kind has more values, its extras go at the end, after the alternating part. Every value must appear exactly once in the result.

The alternating part may start with either kind, and the order of the values doesn't matter. Return any arrangement that follows the rule.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
- Values may repeat, and one kind may be missing.
