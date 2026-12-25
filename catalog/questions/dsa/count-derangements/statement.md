You have `n` items, numbered `1` to `n`, and `n` places, numbered the same way. The own place of item `i` is place `i`.

A derangement is an arrangement in which no item sits in its own place. These are the arrangements that count.

<figure data-figure="question"></figure>

Given `n`, return the number of derangements of `n` items. The number grows fast, so return it modulo `10^9 + 7`, which is the remainder after dividing by `10^9 + 7`.

## Constraints

- `1 <= n <= 3000`
