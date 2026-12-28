## Scan the range for every count

Counting peaks once is easy. But the values keep changing between counts, so an old answer can't be trusted.

The simplest way keeps only the list. An update writes one value. A count looks at every index strictly inside the range and compares it with the two values beside it. The range's first and last index are skipped, because each has a neighbour outside.

The picture below runs the first example. Watch what the second count has to do after a single change.

<figure data-figure="check-each"></figure>

It is always right, because each count reads the list as it is now. But it forgets everything between counts. With 100,000 counts over 100,000 values, that can be 10 billion checks. A count is O(n), an update is O(1), and the copy of the list takes O(n) space.

## Keep peak flags in a Fenwick tree

To avoid repeating checks, we should remember their results. The worry is that one change could spoil many of them. The picture below shows how few it can reach.

<figure data-figure="three-checks"></figure>

A check reads three values, so a value is read by only three checks: its own and its two neighbours'. **An update can change the peak status of three indices at most.**

So keep a flag for every index: 1 for a peak, 0 for anything else. A count is then the sum of the flags strictly inside the range. An update checks three flags again.

The picture below runs the fourth example this way, one query per step. Watch which flags turn orange, and which flag the later counts leave out.

<figure data-figure="peak-flags"></figure>

Updates are now cheap. But adding the flags one by one still takes O(n) for a wide range.

### Add the flags in blocks

Running totals would make each sum quick. But a flag near the front is in almost every running total, so one change would spoil them all. Store counts of shorter blocks instead, so that each flag is in only a few.

Count positions from 1, so index `i` is position `i + 1`. Block `k` ends at position `k`. Its length is the smallest power of two in `k`, which code writes as `k & -k`. The picture below shows the blocks, then one read and one change.

<figure data-figure="blocks"></figure>

- **To add the first `k` flags,** take block `k`, then step down by its length. Stop at 0.
- **To change the flag at position `k`,** fix block `k`, then step up by its length. Stop past the end.

This is a Fenwick tree, also called a binary indexed tree.

A count from `l` to `r` needs two reads. Take the flags up to index `r - 1`, and subtract the flags up to index `l`. That leaves exactly the ones strictly inside. When a flag changes, add the change, +1 or −1, to the blocks that hold it.

The picture below answers the same queries from the blocks.

<figure data-figure="flag-blocks"></figure>

### Why it's correct

Every flag is right before the first query. An update checks again every index whose three values could have changed, so every flag is right after it too. Each flag that changes is also fixed in every block that holds it. So the blocks always match the flags.

The near miss is to check only the index that changed. The picture below runs that on `[1, 3, 2]`, where the last value becomes 5.

<figure data-figure="stale-flag"></figure>

A range of one index needs care too. The subtraction would take away that index's own flag and give -1 when it is a peak. So a range with nothing strictly inside answers 0 straight away.

### Cost

A read or a change touches about log₂ n blocks at most, 17 for 100,000 values. A count makes two reads and an update changes at most three flags, so each query is O(log n) time. Filling the tree at the start is O(n log n). The values, flags and blocks take O(n) space.
