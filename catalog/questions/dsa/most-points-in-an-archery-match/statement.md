Alice and Bob shoot arrows at 12 targets, numbered `0` to `11`. Target `k` is worth `k` points.

Alice shoots first and uses `num_arrows` arrows. `alice_arrows[k]` is how many of them she put on target `k`. Then Bob shoots `num_arrows` arrows too.

Bob takes the points of target `k` only if he has **more** arrows there than Alice. On a tie, he gets nothing for it.

<figure data-figure="question"></figure>

Choose Bob's shots so that he scores as many points as possible. Return a list of 12 counts, where entry `k` is how many arrows he puts on target `k`. The counts must add up to exactly `num_arrows`.

If several lists give Bob the most points, return any one of them.

## Constraints

- `1 <= num_arrows <= 10^5`
- `alice_arrows` has 12 entries, each from `0` to `num_arrows`
- The entries of `alice_arrows` add up to `num_arrows`
