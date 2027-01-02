## Sum each side for every node

Every node needs two sums, and each depends on a different part of the list. The list has up to 100,000 nodes, so the trap is adding up those parts again at every node.

Start with the direct way. Copy the values into an array. For each node, add up the values before it and the values after it. The gap is the absolute difference between the two sums. If any gap is more than `k`, return false.

The picture below runs this on the first example, with `k = 3`. Watch how much of each grid row is coloured.

<figure data-figure="both-sides"></figure>

This is correct but slow. Each of the `n` nodes adds up the other `n - 1` values, so the time is O(n²). For 100,000 nodes that is about 10 billion additions. The array takes O(n) space.

Most of that work is repeated. Move on one node, and almost every value stays on the side it was on.

## One total, one walk

The sum before a node is easy to carry along. Moving on one node adds just one value to it, the one you step past.

The sum after a node needs no adding up either. **The values before a node, its own value and the values after it make up the whole list.** So take two of those parts from the total, and the third is left:

`after = total - before - node.val`

One walk finds `total`. A second walk starts with `before = 0` and does three things at each node, in this order:

1. Work out `after` by subtracting.
2. Compare the gap with `k`, and return false if it is more.
3. Add the node's own value to `before`, ready for the next node.

The picture below checks the same list. Each grid row now reads one node, and the grey cells are the additions we skip.

<figure data-figure="one-walk"></figure>

The sum of everything before a position is called a prefix sum. One variable holds it here, because each node needs only its own.

### Stopping early

Every node has to pass, so one failure settles the answer. The next picture uses the same list with `k = 2`, and the walk ends at the head.

<figure data-figure="stops-early"></figure>

### Why it is right

When the walk reaches a node, `before` holds exactly the values already passed. A node's own value joins only after its check. The total never changes, so subtracting gives the exact `after`. No node is skipped unless the answer is already false. Negative values change nothing, because the three parts still add up to the total.

An empty list needs no special case. Neither walk has a node to visit, so the answer is true.

### Where near misses go wrong

**Rejecting a gap of exactly `k`.** The rule says at most `k`. The picture below runs the strict version on the test `two-nodes-equal`.

<figure data-figure="strict-slip"></figure>

**Counting the node's own value.** With a single node, both sums are 0. If its value stays in `after`, or joins `before` too early, the gap is no longer 0, and the test `single-node` fails.

**Forgetting the absolute value.** `before - after` is negative when the second side is bigger, so it always looks small enough. The test `negatives-false` catches this.

### Cost

Two walks visit each node twice, so the time is O(n): about 200,000 steps instead of 10 billion. We keep only a few numbers, so the space is O(1). The sums can reach 100,000 times 10^9, so they need 64-bit integers.
