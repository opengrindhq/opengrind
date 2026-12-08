A stream of bids arrives in time order. Bid `i` is placed by user `user_ids[i]` at time `timestamps[i]`, in seconds. Two integers, `k` and `w`, set the rule.

A bid made at time `t1` counts for time `t2` when `t2 - t1 < w`. A user qualifies at time `t` when at least `k` of their bids count for time `t`, and the bid placed at time `t` itself counts. For bid `i`, only bids `0` to `i` exist yet; later bids, even ones at the same time, are not counted.

Process the bids in order. For bid `i`, return the row `[a, b]`, where:
- `a` is 1 if the user of bid `i` qualifies at `timestamps[i]`, otherwise 0.
- `b` is the smallest user ID that qualifies at `timestamps[i]`, or -1 if no user qualifies.

Return one row for every bid, in order. A user can stop qualifying simply because time passes, with no new bid from them.

## Constraints

- `user_ids` and `timestamps` have the same length, from 1 to 200000
- `1 <= user_ids[i] <= 10^9`
- `0 <= timestamps[i] <= 10^9`, and `timestamps` never decrease
- `1 <= k <= 200000`
- `1 <= w <= 10^9`
