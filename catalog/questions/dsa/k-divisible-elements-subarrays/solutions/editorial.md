## Collect every valid subarray in a set

Checking the limit is easy. The hard part is that the same values can sit at several places, and they must count once.

A set solves that directly, because it keeps equal contents once. Copy out every subarray and count the elements divisible by `p`. If there are at most `k`, put the copy in the set. The answer is the size of the set.

The picture below runs this on `[4, 3, 4, 3]` with `k = 1` and `p = 2`. Each cell is one subarray: its row is the start, its column the end. Watch for the orange cells, where the set already holds the same values.

<figure data-figure="collect"></figure>

Of the 10 subarrays, two are over the limit and three are repeats. That leaves 5.

This is correct but wasteful. `[4, 3, 4]` is `[4, 3]` with one more number, yet we copy and count all three again. There are about n²/2 subarrays, each up to `n` long, so this is O(n³) time. The set can hold O(n³) values too. For 200 numbers, that is over 1.3 million values copied.

## Prefix tree shared by all starts

We should pay for one number at a time, not for the whole subarray again.

So fix the start and let the end move right. The count of divisible elements then only needs the new number. It never goes down. Once it passes `k`, every longer subarray from this start is over the limit too, so we can stop.

That leaves the repeats. Keep every walk in one tree, with one number on each node. The path from the root to a node spells one subarray. Two starts that read the same numbers follow the same path. This tree is called a trie, or prefix tree.

So a subarray is new exactly when its last number needs a new node. We never compare whole subarrays. We count nodes.

The picture below runs this on the same example. Each start begins again at the root, and each step reads one number. Watch two things: the walk from start 0 stops at the second 4, and start 2 walks onto nodes that are already there.

<figure data-figure="walk"></figure>

The tree ends with 5 nodes below the root, so the answer is 5. The last cell of row 0 was never read.

### Why the count is right

- **Nothing is missed.** Every allowed subarray begins at some start. All its shorter beginnings are allowed too, so the walk reaches its end before it stops.
- **Nothing counts twice.** The same values always follow the same path from the root, so they end on the same node. A node is made once.

The limit is **at most** `k`, so stop only when the count goes over it. Stopping when the count reaches `k` returns 1 on `nums = [4, 1]`, `k = 1`, `p = 2`. The answer is 3, because `[4]` and `[4, 1]` each hold exactly one divisible element.

Stopping means leaving this start, not skipping the number. If the walk skips the second 4 and reads on, it spells `[4, 3, 3]`, which is not a subarray. On the example above, that returns 6.

### Cost

Together the starts read at most n(n + 1)/2 numbers, and each takes one lookup in a hash map. That is O(n²) time on average. Each number read adds at most one node, so the space is O(n²). For 200 numbers, that is at most 20,100 nodes.
