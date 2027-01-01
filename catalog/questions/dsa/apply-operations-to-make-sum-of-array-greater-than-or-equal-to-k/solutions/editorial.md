## Try every array size

Both operations make the sum grow, but they depend on each other. A copy is only worth as much as the element it copies.

So the order matters. The picture below does two adds and two copies, in two orders. Watch the last line of each.

<figure data-figure="raise-first"></figure>

Doing the adds first is never worse. After `adds` adds, no element can be above `1 + adds`, whatever the order. Raising the first element all the way, then copying it, makes every element exactly that big.

So a plan is just two numbers: `count`, how many elements the array ends with, and `value`, how big each one is. It takes `value - 1` adds and `count - 1` copies, because the array already starts with one 1.

Fix the count, and the value follows. It is the smallest integer with `count × value >= k`, which is `k / count` rounded up. So try every count from 1 to `k` and keep the cheapest. A count above `k` only adds copies.

The picture below uses `k = 7`, the test `seven-trap`. Watch the adds fall as the copies rise.

<figure data-figure="every-count"></figure>

Two, three and four elements all cost 4. Five and six elements still need elements of 2, so they pay for more copies and save no adds. Seven elements need no adds, but six copies.

Round the value up, never down. For `k = 7`, two elements of 3 cost only 3 operations, but they sum to 6.

This is one pass over `k` counts: O(k) time and O(1) space. That is fast enough for 100,000, but most of those counts never had a chance.

## Try counts up to the square root

Swap the two numbers of a plan. Two elements of 4 become four elements of 2. The sum is the same, 8, and so is the cost: `3 + 1` and `1 + 3`.

So a plan with many small elements has a twin with few big ones. Trying the small count settles both.

The picture below runs this on `k = 7` again. The middle row shows the swapped array. Watch each step cross out the sizes it settles.

<figure data-figure="swap"></figure>

Three tries settle all seven sizes.

### Why nothing is missed

Let `limit` be the first integer above the square root of `k`. Then `limit` elements of `limit` already reach `k`. A plan with both numbers at `limit` or more is no cheaper than that, and the loop tries count `limit`.

In any other plan, one number is below `limit`. Swap if needed, so that it is the count. The loop tries that count too.

Stopping before the root is a real mistake. For `k = 9`, the test `nine-square`, it never tries three elements. It returns 5, and the answer is 4.

### Cost

There are about `√k` counts to try, each with constant work. That is O(√k) time. For `k = 100,000` it is 317 tries in place of 100,000. Only a few numbers are stored, so it is O(1) space.
