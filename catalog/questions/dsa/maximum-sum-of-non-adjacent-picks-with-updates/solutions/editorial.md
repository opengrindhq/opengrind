## Redo the one-array answer after every update

One update changes one value. But that value can change which picks are best all along the list.

Start with a single list. Walk it from the left and keep two sums:

- **Pick:** the best sum that picks the current value. Its neighbour was skipped, so it adds the value to the last skip sum.
- **Skip:** the best sum that leaves the current value out. It is the larger of the last two sums.

At the end, the larger of the two is the answer for that list. For an update, change the value and walk again.

The picture below does this on Example 4. Watch the second update. It changes only position 1, yet every column is filled again.

<figure data-figure="walk-again"></figure>

It is correct, because each value is either picked or skipped, and both cases are kept. But 50,000 updates over 50,000 values take 2.5 billion steps. That is O(n × q) time and O(n) space.

Most of that work repeats. After an update at position 1, the values from position 2 on are the same as before. We want to keep what we learned about them.

## Segment tree of four values per node

Cut the list in two. An update touches one half, so the other half's work still holds. Can we join the two halves without walking them?

The best sum of each half isn't enough. Both halves may have picked the value at the cut, and those two values are neighbours. So a half must also say which of its end values it picked. Two ends, each picked or skipped, make four numbers.

The picture below starts with the two bests that clash, then joins the halves with four numbers each.

<figure data-figure="cut"></figure>

At the cut there are three allowed choices: neither side is picked, only the right side, or only the left side. Each of the whole list's four numbers is the largest over those three. The join costs the same for halves of any length.

### Build the tree

Cut each half again, down to single values. Every stretch becomes a node, and its two halves are its children. This is a segment tree. A single value is both the first and the last of its stretch, so "only the last" is impossible, and so is "only the first". We mark an impossible choice with −∞, so it never wins.

The picture below fills the tree from the bottom. The grid shows the three choices compared for each number.

<figure data-figure="build"></figure>

The code wants the number of leaves to be a power of two, so it adds extra leaves at the end. Each holds the value 0, and picking a 0 changes no sum.

### Update one path

Only the nodes above a position cover it. So an update rewrites one leaf, then joins again each node on the way to the top. The largest of the top node's four numbers is the best sum for that update.

The picture below runs both updates of Example 4. Watch how much of the tree stays blue or plain.

<figure data-figure="update"></figure>

### Why it's correct

Any allowed set of picks splits at the cut into picks on the left and picks on the right. Each side matches one of its half's four choices, and the pair is one of the three the join compares. So no allowed set is missed, and no two neighbours across a cut are ever both picked.

If the join also allows both sides of the cut, `[5, 5]` gives 10, but the answer is 5.

Taking only the even positions or only the odd ones fails too. On `[4, 1, 1, 9]` the best picks are 4 and 9, for 13. The gap between them is two values, so they mix even and odd. Splitting that way gives at most 10.

### Cost

Building joins each node once, which is O(n) time. An update joins one node per level. For 50,000 values that is 16 joins, not 50,000 steps. In total it is O((n + q) log n) time at most, and O(n) space.

One best sum can reach 2.5 billion, which is past 32 bits. Keep the sums in 64 bits, and take the modulus only of the running total. The four numbers must stay exact, because the joins compare them.
