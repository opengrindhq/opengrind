You are given a string `num` of digits. Its indices start at `0`, so the first digit is at an even index.

A string is balanced when the digits at even indices add up to the same total as the digits at odd indices.

Return how many distinct rearrangements of `num` are balanced, modulo `10^9 + 7`. Two rearrangements are distinct when they differ at some index, so swapping two equal digits gives nothing new. `num` itself counts if it is balanced. If no rearrangement is balanced, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= num.length <= 80`
- `num` contains only the digits `0` to `9`, and it and its rearrangements may start with `0`.
