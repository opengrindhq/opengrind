## Try every order

It is hard to see which orders are possible. Unlocking one computer may make others available, so the choices seem to depend on each other.

The direct way is to try them all. Keep the order so far. Look for a locked computer that some unlocked one can open: a lower number and a strictly lower complexity. Unlock it, go on with the rest, then back up and try the next one. This is called backtracking.

The picture below runs it on the first example. Watch the last two computers swap: neither one has to wait for the other.

<figure data-figure="every-order"></figure>

No order is missed, because every computer that can go next is tried. But the number of orders explodes. With 14 computers there can be more than 6 billion. The time is O(n! × n): there can be `(n - 1)!` orders, and building one takes about `n²` checks. The space is O(n) for the order and the calls.

## Check the root, then count orders of the rest

In the tree, no choice was ever refused. Computer 0 comes before every other computer, and it is unlocked from the start. If it is also lower than all of them, its password opens any of them at any turn. Then nobody has to wait.

So what if some computer is not above computer 0? The picture below checks them one at a time, on the fourth example.

<figure data-figure="blocked"></figure>

### One blocked computer makes the answer 0

Call a computer blocked if its complexity is at or below computer 0's. Suppose some blocked computer were the first of its kind to be unlocked. It needs a strictly lower computer that is already unlocked. But by then only computer 0 and computers more complex than it are unlocked. None of those is lower. So it can't happen. That computer stays locked, and no order is complete.

A tie is blocked too. On `complexity = [5, 5]`, a check that only looks for a strictly lower computer returns 1. The answer is 0.

### Otherwise, count the orders

When nobody is blocked, every order of the other computers is possible. Count them by how many are still locked. With `k` locked, any of the `k` can go next, and the others then follow in as many orders as the row above says.

<figure data-figure="count"></figure>

The total for `n - 1` computers is `1 × 2 × ... × (n - 1)`. This product is the factorial of `n - 1`. It gets huge, so take it modulo `10^9 + 7` after each multiplication. The result is the same, and the numbers stay small.

### Cost

One pass compares each computer with computer 0, and one pass multiplies. That is O(n) time. Only a few numbers are kept, so it is O(1) space.
