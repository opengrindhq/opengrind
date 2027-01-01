## Try every pick

Each item has only two possible values, yet the number of ways to pick `k` of them grows very fast.

The direct way is to pick the items one at a time. Try `a` for the first item, then `b`, and do the same for every item after it. When all `k` are picked, record the total. At the end, put the totals in a set, which keeps each value only once, and sort them.

The picture below picks three items worth 5 or 1. Each way down the tree is one full pick. Equal totals share a colour: watch how often they repeat.

<figure data-figure="every-pick"></figure>

It is correct, because every pick is tried. But each extra item doubles the number of picks. That is O(2^k) time, and O(2^k) space for the recorded totals. `k` can be 5,000, so this never finishes.

## Try every split

The repeats show the way out. 5 + 1 + 1, 1 + 5 + 1 and 1 + 1 + 5 are the same items in a different order, so they have the same total.

So the order never matters. Only the number of items worth `a` does. If `countA` items are worth `a`, the other `k - countA` must be worth `b`, and the total is fixed:

`total = countA × a + (k - countA) × b`

The picture below puts all eight picks in a grid, one row for each count of 5s. Watch one sum settle a whole row.

<figure data-figure="one-per-count"></figure>

So loop over the counts from 0 to `k`, put each total in a set, then sort the set.

### Why nothing is missed

Every pick has some number of items worth `a`, and that number is between 0 and `k`. The loop tries each of these counts, so it reaches the total of every pick.

Both ends count. There are `k + 1` counts, not `k`. A loop that stops at `k - 1` never tries the pick where every item is worth `a`. With `a = 5`, `b = 1` and `k = 2`, it returns 2 and 6 and misses 10.

### When totals repeat

Adding one more `a` in place of a `b` changes the total by `a - b`. When the values differ, every count gives a different total. When they are equal, every count gives the same one. The picture below shows that case, where the set matters.

<figure data-figure="same-value"></figure>

The sort matters too. When `a` is smaller than `b`, the totals come out from largest to smallest.

### Cost

The loop works out `k + 1` totals, and sorting them takes O(k log k) time. The set takes O(k) space.

We can even drop the set and the sort. If `a` equals `b`, return the single total `k × a`. Otherwise start at `k` times the smaller value and add the difference between the two values `k` times. That is O(k) time.
