## Try every kept set of roads

Pick any subset of roads to keep. The subset works when both travellers can reach every node using only their allowed roads in it. The answer is the number of roads outside the smallest subset that works. There are 2 to the power of the number of roads subsets, so this only works for a handful of roads: O(2^m · m · α(n)) time, where α is the inverse Ackermann function, which is tiny in practice.

## Shared roads first, then each traveller's own

Keep two groupings of nodes, one for each traveller. At the start, every node is in a group of its own.

Add the shared roads first. A shared road joins the two nodes in both groupings. If it joins two groups that were separate for either traveller, it is kept, and it counts once. It is worth adding first because one kept road can serve both travellers.

Then add the first traveller's roads to the first grouping, and the second traveller's roads to the second. A road is kept only when it joins two groups that were separate for its owner. Any road that joins nothing new is removed.

At the end, both groupings must be a single group. If not, the answer is -1. Otherwise the answer is the number of roads not kept.

Walk through `n = 3` with the roads `[3, 1, 2]`, `[3, 2, 3]`, `[3, 1, 3]` and `[1, 1, 2]`:

- The shared road from 1 to 2 joins two groups for both travellers, so it is kept.
- The shared road from 2 to 3 joins two groups for both, so it is kept. Each traveller now reaches everyone.
- The shared road from 1 to 3 joins nothing new for either traveller, so it is removed.
- The first traveller's road from 1 to 2 joins nothing new, so it is removed.

Two roads are kept and two are removed, so the answer is 2.

Each road costs a couple of near-constant grouping steps, so the work is O(m · α(n)) time and O(n + m) space.
