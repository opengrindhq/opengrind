## Climb one parent at a time

Finding one ancestor is easy. The hard part is finding tens of thousands of them in a deep tree.

Start with the simplest way. Keep the parent array, and follow `k` parent links from the node. If a link leads to -1, the climb has passed the root, so stop and return -1.

The picture below answers the three questions of the fourth example. Watch the second question: it climbs links the first one already climbed.

<figure data-figure="climb"></figure>

This is correct, because the k-th ancestor is by definition `k` links up. But each question costs O(k) time. In a chain of 50,000 nodes, one climb can be almost 50,000 links long. With 50,000 questions, that can pass a billion steps. The space is O(n), for the parent array.

## Jump by powers of two

The tree never changes, so we can do some climbing before any question arrives. Storing the answer for every node and every `k` would need up to n² entries. That is 2.5 billion here, far too many.

We don't need every `k`. **Any `k` is a sum of different powers of two: 1, 2, 4, 8 and so on.** So 5 steps are a jump of 1 and a jump of 4. If each node knows where those few jumps land, a question needs only a few of them.

### Prepare the jumps

A jump of 1 is the parent link. A jump of 2 is two jumps of 1, and a jump of 4 is two jumps of 2. In general, a jump of `2^j` steps is two jumps of `2^(j-1)`.

So we keep a table with one row for each size and one column for each node. Every row comes from the row above it. The picture below fills the table for the same tree.

<figure data-figure="doubling"></figure>

A jump that passes the root is stored as -1. If the first half already lands on -1, the whole jump is -1 too.

### Answer a question

The binary digits of `k` say which jumps add up to it. The number 5 is 101 in binary, which means 4 + 1. Read the digits from the right, and make one jump for each 1.

The picture below answers the three questions this way. Watch the first one: the climb took five links, and this takes two jumps.

<figure data-figure="jumps"></figure>

This method is called binary lifting. It works on any tree that stays fixed while many questions climb it.

### Why it's correct

The jumps made add up to exactly `k`, and each one lands where that many single links would. So the last jump ends on the k-th ancestor. Once a jump lands on -1, we stop, because no later jump can come back into the tree.

That stop matters. The test `past-root-more-bits` leaves the tree while a larger jump is still waiting. In Python, reading column -1 gives the last node's entry, so a real node comes back in place of -1.

### Fill row by row

The order of filling matters too. It is tempting to finish one node's whole column before starting the next. The picture below does that on the test `reversed-chain`, where most parents have bigger labels than their children.

<figure data-figure="label-order"></figure>

Going row by row avoids this. When a row starts, the row it reads is already complete, whatever the labels are.

### Cost

For 50,000 nodes, 16 rows are enough, because 50,000 has 16 binary digits. That makes O(n log n) time to set up and O(n log n) space, or 800,000 entries here. Each question makes at most one jump per digit of `k`, so it takes O(log n) time.
