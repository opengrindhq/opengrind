## Replay the queries on the array

Every query lets you choose which positions to lower. That looks like a huge number of choices to try.

But there is nothing to decide. A number above 0 has to come down anyway, and lowering it doesn't affect any other position. So let every query take 1 off each number it covers that is still above 0. At the end, check that every number is 0.

The picture below runs this on the fourth example. Watch the bottom row, which shows what is left after each query.

<figure data-figure="take-ones-off"></figure>

The check for "still above 0" matters. Without it, a number that has reached 0 would drop to -1. On `zeros-only` that returns `false`, but the answer is `true`.

This is correct, but slow. With `n` positions and `q` queries, one query may cover the whole array, so the time is O(n · q). At the limits that is 10 billion steps. The copy of the array takes O(n) space.

## Count the covering queries with a difference array

Look at the finished picture again, but read down one column. Each query covering a position can take 1 off it, once. So only one thing matters: how many queries cover the position.

If that count is at least the number in `nums`, the position can reach 0, and any spare queries skip it. If the count is smaller, nothing can save it. The answer is `true` when no position is short.

Now we need every count without touching every covered cell. Walk along the positions from left to right. The count goes up by 1 where a query starts, at `l`. It goes down by 1 just after the query ends, at `r + 1`. In between, that query changes nothing.

So write only those two changes for each query. A list of changes like this is called a difference array.

<figure data-figure="two-writes"></figure>

Then walk the array once, adding the changes up. The running total at each position is its count. The picture below compares it with `nums` on the way, and stops at the first short position.

<figure data-figure="count-the-covers"></figure>

One short position settles it. To answer `true`, the walk has to reach the end without meeting any. That is what happens on the third example.

<figure data-figure="every-position-passes"></figure>

### Why the count is right

When the walk reaches position `i`, it has added 1 for every query that starts at or before `i`. It has taken 1 off for every query that ended before `i`. What remains is exactly the queries that cover `i`.

### Two traps

A query still covers `r`. Taking the 1 off at `r` instead of `r + 1` ends every query one position early. On `trap-end-inclusive`, the query `[0, 0]` then cancels itself out, and the result is `false` instead of `true`.

A query that reaches the last position writes at `r + 1`, which is one past the end of `nums`. So the list of changes needs `n + 1` boxes. With only `n`, even `single-true` writes outside the list.

### Cost

Each query makes two writes, however long it is, and the walk visits each position once. That is O(n + q) time. The changes take O(n) space.
