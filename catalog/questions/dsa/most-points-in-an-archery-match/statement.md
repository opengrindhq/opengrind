Alice and Bob are opponents in an archery match with 12 targets, numbered `0` to `11`. Target `k` is worth `k` points.

Alice shoots `num_arrows` arrows first, and then Bob shoots `num_arrows` arrows. Alice's counts are given as `alice_arrows`, where `alice_arrows[k]` is how many she put on target `k`.

Scoring for each target `k` works like this. If Bob shot more arrows at target `k` than Alice did, Bob takes its `k` points. Otherwise Alice takes them. If neither shot at target `k`, nobody scores there.

Bob wants as many points as he can. Return `bob_arrows`, a list of 12 counts where `bob_arrows[k]` is how many arrows Bob puts on target `k`. The counts must add up to `num_arrows`. If several allocations give Bob the most points, any one of them is accepted.

## Constraints

- `1 <= num_arrows <= 10^5`
- `alice_arrows` has 12 entries, each from `0` to `num_arrows`
- The entries of `alice_arrows` add up to `num_arrows`
