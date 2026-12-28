You are given a positive integer `x`. Find the smallest positive integer `y` for which the sum `x + y` follows both rules:

- Written in binary, with no leading zeros, it reads the same forwards and backwards.
- Its highest set bit, the leftmost `1`, is in the same position as the highest set bit of `x`. So it has as many bits as `x`.

Return `y`. If there is no such `y`, return `-1`.

In the picture below, `x` is `5`. Adding 1 gives `110`, which reads `011` backwards. Adding 2 gives `111`, so the answer is `2`. Adding 3 gives `1000`, which has one bit too many.

<figure data-figure="question"></figure>

`y` is at least 1, so `x` itself never counts, even when it reads the same both ways.

## Constraints

- `1 <= x <= 10^9`
