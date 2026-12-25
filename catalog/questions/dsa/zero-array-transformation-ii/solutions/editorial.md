## Apply each query and test every element

Each query lets you choose a different amount for every position. That looks like a huge number of choices.

But the positions don't affect each other, so take one position at a time. The most it can lose is the sum of the amounts of the queries that cover it. If that sum is at least its number, it can reach exactly zero, because a query may take less than its amount. If the sum is smaller, nothing can save it.

So keep that sum for every position. Add the queries one at a time. After each one, compare every sum with its number in `nums`. The first count where no position is short is the answer. An array that is already all zeros needs 0 queries.

The picture below runs this on the fourth example. Watch the red cells in the "can lose" row: one of them is enough to fail.

<figure data-figure="one-more-query"></figure>

The totals over the whole array would mislead you. In `one-cell-short-trap`, the queries can take 12 in all and `nums` adds up to 4. Yet position 0 needs 4 and can lose only 2, so the answer is `-1`.

This is correct, but slow. A query can cover the whole array, and the test after it reads the whole array again. With `n` positions and `q` queries, that is O(q · n) time in the worst case. The sums take O(n) space.

## Search over the number of queries

The first approach checked every count in turn: 1, 2, 3, 4, then 5. Most of those checks can be skipped.

One more query never lowers what a position can lose. So if some count works, every larger count works too. The counts split once: too few on the left, enough on the right. One check in the middle settles a whole side.

First check all `q` queries together. If even they are not enough, the answer is `-1`. Otherwise keep two counts, `lo` and `hi`, with the answer always between them, and check the middle one, `mid`.

- If `mid` works, drop every larger count. `hi` moves onto `mid`, which may be the answer.
- If `mid` fails, drop it and every smaller count. `lo` moves to `mid + 1`.

The picture below runs this on the same example. Watch the crossed-out counts: most of them were never checked.

<figure data-figure="halve-counts"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Checking one count quickly

Each check still has to add up its queries, and filling every covered cell is slow. Look along one query's row instead. Its amount appears at `l` and disappears just after `r`. So write only those two changes: add `val` at `l`, and subtract it at `r + 1`. One spare box after the last position takes the changes of queries that reach the end.

The next two pictures run the whole search on a smaller case, `ends-early-trap`, with three queries. They check a count of 3, then 1, then 0. The first picture shows only the writes.

<figure data-figure="two-writes"></figure>

Then one walk from left to right adds the changes up. The running total at each position is exactly the sum of the queries that cover it. Watch how a check stops at the first short position.

<figure data-figure="walk-total"></figure>

A list of changes like this is called a difference array.

### Why nothing is missed

A count is dropped for one of two reasons: it is too small, or a smaller count also works. The answer is neither, so it is never dropped. `mid` is always below `hi`, so each check shrinks the range until one count is left.

### Three traps

The search always ends on some count, even when none works. Without the first check of all the queries, `no-coverage` returns 1, but the answer is `-1`.

A query still covers `r`. Taking its amount off at `r` instead of `r + 1` returns 2 on `ends-early-trap`, but the answer is 1.

The range of counts must start at 0. Starting at 1 returns 1 on `already-zero`, where no query is needed.

### Cost

One check writes two boxes for each query and walks the array once, so it takes O(n + q) time. The search makes about log q checks. That is O((n + q) log q) time in all. The changes take O(n) space.
