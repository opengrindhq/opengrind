## Dynamic programming by rounds and pigs

Let `dp[p][r]` be the maximum number of buckets distinguishable using `p` pigs across `r` testing rounds. In round 1, suppose `k` of the `p` pigs die. Those `k` pigs can be any subset of size `k`, and the remaining `p - k` living pigs have `r - 1` rounds left. Summing over all possible subsets gives `dp[p][r] = sum(comb(p, k) * dp[p - k][r - 1] for k in range(p + 1))`. Increment `p` until `dp[p][rounds] >= buckets`. This takes O(p² × rounds) time and O(p × rounds) space.

## Multiply states per pig

Instead of tracking pigs individually, consider how much information one pig yields over the whole experiment. The number of test rounds available is `rounds = minutes_to_test // minutes_to_die`.

A pig can die in round 1, round 2, ..., round `rounds`, or survive all rounds without dying. That gives `rounds + 1` mutually exclusive outcomes for each pig.

With `p` pigs, each pig acts as an independent digit in base `rounds + 1`. Together, `p` pigs can produce `(rounds + 1)^p` distinct combined outcomes. By assigning each bucket a unique coordinate, the exact round each pig dies directly reveals the poisoned bucket. To guarantee finding the poison, we need `(rounds + 1)^p >= buckets`.

Starting with `p = 0`, repeatedly multiply by `rounds + 1` until the product reaches or exceeds `buckets`.

On `buckets = 9`, `minutes_to_die = 10`, and `minutes_to_test = 20`:
- Number of rounds: `20 // 10 = 2`.
- Outcomes per pig: `2 + 1 = 3` (dies in round 1, dies in round 2, or lives).
- For `p = 0`: `3^0 = 1 < 9`.
- For `p = 1`: `3^1 = 3 < 9`.
- For `p = 2`: `3^2 = 9 >= 9`. Stop and return 2.

Because `p` grows logarithmically with `buckets`, this takes O(log(buckets)) time and O(1) space.
