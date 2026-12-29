## Try every removal

Removing a pair can only help, but the pairs overlap. A subarray that two pairs block stays blocked when one of them goes. So we can't tell what a removal is worth by looking at that pair alone.

The simplest way is to try them all. Leave out one pair, count the open subarrays, put it back, and move on.

Counting is quick if we fix where the subarray ends. Say it ends at `r`. A pair whose larger number is at most `r` is complete: any start up to its smaller number takes in both of its numbers. So each complete pair blocks the starts from 1 to its smaller number. The one that reaches furthest decides, and every later start is open.

The picture below does this for five pairs on a row of seven. Each step leaves out one pair and colours the whole grid again.

<figure data-figure="every-removal"></figure>

It is correct, because every removal is counted. But each count walks the whole row and the whole list. With `p` pairs that is O(p × (n + p)) time and O(n) space. For 100,000 numbers and 200,000 pairs, that is far too slow. Watch how little changes between two steps: we should count once, and work out what each removal adds.

## Sweep the ends and keep the best two limits

Dropping a pair opens a subarray only when that pair is the only one blocking it. So the gain of a pair is the number of subarrays it blocks alone.

To see which those are, fix the end again. The picture below fixes it at 5, where three pairs are complete. Each blocks a run of starts beginning at 1. Then it counts the pairs that block each start.

<figure data-figure="one-end"></figure>

Starts 1 and 2 have two pairs or more against them, so no single removal helps. Start 3 is blocked by `[3, 5]` alone. Starts 4 and 5 are open.

Two numbers are enough to say this for any end:

- `top` is the furthest start any complete pair blocks, and `owner` is the pair that reaches it.
- `second` is the furthest start blocked by any of the other complete pairs.

Starts up to `second` are blocked at least twice. Starts from `second + 1` to `top` are blocked by `owner` alone. The rest are open.

So move the end from left to right. When a pair becomes complete, update `top` and `second`. Then add `r - top` to the open count, and `top - second` to the owner's gain. The picture below runs this. Watch the blue and orange cells: each one adds 1 to the gain of the pair in the same colour.

<figure data-figure="sweep"></figure>

With every pair kept, 15 subarrays are open. The largest gain is 3, from `[2, 3]`, so the answer is 18. The pair `[3, 5]` reaches further but gains only 2, because `[2, 3]` still blocks most of its starts.

### Why it is correct

Every subarray has one end, so it is looked at in exactly one column. There it is open, blocked by one pair, or blocked by more. Dropping a pair opens exactly the cells it blocks alone, and those are the cells its gain counts.

A tempting shortcut is to drop the pair with the largest smaller number. On `n = 4` with `[4, 2]` and `[1, 2]`, that drops `[4, 2]` and leaves 7 open. Dropping `[1, 2]` leaves 8, because it is complete earlier and blocks on more ends.

When a new pair ties with `top`, it becomes `second`. Then `top - second` is 0, which is right: two pairs block the same starts, so losing one opens nothing. This also covers a pair that is on the list twice.

### Cost

Each end is visited once, and each pair is taken in once, at its larger number. That is O(n + p) time. The pairs grouped by their larger number and the list of gains take O(n + p) space. The count can reach about 5 billion, so C++ and Java need a 64-bit integer.
