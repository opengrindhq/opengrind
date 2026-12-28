A stream of bids arrives in time order. Bid `i` is placed by user `user_ids[i]` at time `timestamps[i]`, in seconds. Several bids can have the same time.

A bid counts while it is less than `w` seconds old: a bid made at time `t1` counts at time `t2` when `t2 - t1 < w`. A user **qualifies** at a moment when at least `k` of their bids count.

Process the bids in order. For bid `i`, only bids `0` to `i` exist, so the bid itself is included and later bids are not, even ones at the same time. Return the row `[a, b]`, where:
- `a` is 1 if the user of bid `i` qualifies at `timestamps[i]`, otherwise 0.
- `b` is the smallest user ID that qualifies at `timestamps[i]`, or -1 if no user qualifies.

Return one row for every bid, in order.

<figure data-figure="question"></figure>

A user can stop qualifying just because time passes, with no new bid from them.

## Constraints

- `user_ids` and `timestamps` have the same length, from 1 to 200000
- `1 <= user_ids[i] <= 10^9`
- `0 <= timestamps[i] <= 10^9`, and `timestamps` never decrease
- `1 <= k <= 200000`
- `1 <= w <= 10^9`
