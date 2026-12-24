## Scan each query

One range is easy. The hard part is that there are 100,000 of them over the same list, and they overlap.

For one range, Kadane's scan needs a single pass. It keeps two numbers: the best sum ending at the current value, and the best sum seen so far. At each value, the first number either carries on or starts again from that value.

The picture below answers the first example this way. Watch how often the same columns turn blue.

<figure data-figure="scan-again"></figure>

It is correct, because each scan reads its whole range. But a query can cover the whole list, so 100,000 queries over 100,000 values take about 10 billion steps. That is O(N × Q) time and O(1) extra space.

We want to do work once and use it for many ranges. The best sum alone isn't enough to keep. From the best of two neighbouring stretches, you can't tell the best of both together.

## Merge summaries in a tree

What is missing is any sum that crosses from one stretch into the next. Such a sum ends the left stretch and starts the right one. So keep four numbers for each stretch:

- **Total:** the sum of all its values.
- **Prefix:** the best sum that starts at its first value.
- **Suffix:** the best sum that ends at its last value.
- **Best:** the best sum anywhere in it.

The picture below joins two halves of the first example's list using only these numbers.

<figure data-figure="join"></figure>

The join takes a few additions, however long the stretches are. Its result is again four numbers, so it can be joined again.

### Build the tree

Cut the list in half, then cut each half, down to single values. Every stretch becomes a node, and its two halves are its children. A single value is its own total, prefix, suffix and best. Every other node is the join of its children.

This is a segment tree. The picture below fills it from the bottom up. Watch the small grid at the bottom: each number has only two or three candidates.

<figure data-figure="build"></figure>

### Answer a range

Start at the top node. There are three cases:

- The stretch is wholly inside the range: hand up its four numbers.
- It is wholly outside: hand up nothing.
- It is partly inside: ask both children, then join what they hand up, left before right.

The picture below answers Example 4, the range 1 to 4 of the same list. Watch the green nodes. Together they are exactly the range.

<figure data-figure="answer"></figure>

### Why it's correct

Any subarray of two joined stretches lies in the left one, lies in the right one, or crosses the cut. The join compares the best of all three, so nothing is missed. The green nodes cover the range once, in order, so joining them gives the range's own four numbers.

Leaving out the crossing case is the usual slip. On `[1, 2, 3]` it returns 3, but the whole list sums to 6.

Order matters too. If a query joins its right part before its left, it returns 9 on Example 4, not 8, because it puts values side by side that aren't neighbours.

The last slip is counting a part outside the range as four zeros. That lets a sum be empty. On `[-3, -1, -4, -1, -5]`, the range 1 to 3 then gives 0, but the answer is -1. So a part outside the range hands up nothing at all, and the join returns the other part unchanged.

### Cost

The tree has 2N − 1 nodes and each is joined once, so building takes O(N) time and O(N) space.

A query goes down from the top. On each level, at most two nodes are partly inside the range: the ones holding its two ends. Only those ask their children, so a query visits at most four nodes on a level. For 100,000 values the tree has 18 levels, so that is at most 72 nodes, not 100,000 values. Each query takes O(log N) time. Everything together is O(N + Q log N).
