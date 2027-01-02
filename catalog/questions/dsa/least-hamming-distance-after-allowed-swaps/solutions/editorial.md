One swap is easy to judge: does it put a value where the target wants it? The hard part is that pairs share positions. A value can travel through a chain of swaps, so judging one pair at a time misses most of what is possible.

## Try every order the swaps can reach

Start with `source` as it is. Use each allowed swap on it once, and every order you haven't seen joins a list. Then do the same for the next order in the list. For each one, count the positions that differ from `target`. The smallest count is the answer.

The picture below runs this on the fourth example. Watch the 20, which starts at position 2. It visits positions 0 and 4 too.

<figure data-figure="every-order"></figure>

It's correct, because no reachable order is skipped. The number of orders is the problem. Ten linked positions holding different values have 3,628,800 orders.

Say `R` orders are reachable, with `n` positions and `m` swaps. Each order is compared once and swapped `m` times, and each of those touches `n` values. That is O(R × n × (m + 1)) time and O(R × n) space.

## Pool each group's values and match the target

Look again at the list of orders. No swap joins positions 2 and 4. Still, the 20 reached both, by passing through position 0.

**Positions linked by swaps, directly or through others, can hold their values in any order.** So the order inside a group doesn't matter. Only the group's values do, and how many copies it has of each.

First, find the groups. Each position keeps a parent, and following parents leads to its group's root. For each swap, find the roots of both ends, then point one root at the other. This is called union-find. Watch the last step, where position 0 already belongs to a group.

<figure data-figure="join"></figure>

Next, count the copies of each source value in each group. Then go through the target. If the position's group has a copy of the value left, use it up and count a match. If not, the position must differ.

<figure data-figure="spend"></figure>

Two positions miss out, for different reasons. Position 4 needs a 20, but position 0 took the only one. Position 5 needs a 50, and a spare 50 exists, but in another group.

### Why it's correct

No swap crosses between groups, so a position can only get a value from its own group. Each copy can fill only one position. So for each value, a group's matches can't exceed its copies, or the number of positions that want it. The walk reaches exactly the smaller of the two.

Those matches can all happen at once, because a group can reach any order. Pick a position whose removal leaves the others linked; there always is one. Carry the value it should hold to it, one swap at a time, then leave it alone. The rest are still linked, so repeat.

Two near-misses are common. One keeps a set of values for each group, and forgets how many copies there are. On `source = [1, 1, 2]` and `target = [1, 1, 1]`, all linked, it returns 0, but the answer is 1.

The other links the two positions of a swap and not their roots. In the fourth example, position 0 gets parent 2, then parent 4 instead. Position 2 is cut off, and the result is 4 where the answer is 2.

### Cost

Each find points the positions it passes nearer the root, so walks stay short: O(log n) each on average. With `n` positions and `m` swaps, finding the groups costs O((n + m) log n). Counting and matching are one pass each over the arrays. Together that is O((n + m) log n) time.

The parents, the groups and the counts each hold at most `n` entries, so it is O(n) space.
