## Store every interval, merge when counting

Adding up lengths is easy, but it's wrong as soon as two intervals share numbers. Add 1 to 10, then 3 to 5: the lengths make 13, and only 10 numbers are covered.

We can't mark the covered numbers one by one either. One interval can hold a billion of them.

So work with whole intervals. Join the ones that share numbers into runs. A run is one stretch, from its first number to its last. Two runs never share a number, so their lengths can be added safely.

Sorting makes the joining easy. Take the intervals in order of start, and grow one run at a time. If the next interval starts at or before the run's end, it joins the run. If it starts later, the run is finished, because everything still to come starts later too.

The picture below runs the fourth example, one interval per step. Watch the blue run grow, then turn green when it's finished. The last run turns teal.

<figure data-figure="merge-each-count"></figure>

When an interval joins, the run ends at the larger of the two ends. An interval that lies inside the run must not pull its end back.

This is correct, but the second count repeats all the work of the first. With `n` intervals stored, a count sorts in O(n log n) time. An add is O(1), and the space is O(n). With thousands of counts over nearly 100,000 intervals, that is too slow.

## Keep disjoint intervals in order, with a running total

Why throw the runs away after each count? Keep them, and fix them as each interval arrives. We'll call a stored run a piece. No two pieces share a number, and the pieces stay in order. Intervals that share no numbers are called disjoint.

A new interval changes only the pieces it shares numbers with. They all join it into one piece. The total grows by the length of the joined piece, minus the lengths of the pieces it replaced. What is left is exactly the numbers that are new.

Which pieces are those? The pieces are sorted and disjoint, so their starts go up, and so do their ends. We keep the two in separate lists, `starts` and `ends`, and binary-search each one:

- `first` is the first piece that ends at `left` or later. Every piece before it ends too early to share a number.
- `stop` is the first piece that starts after `right`. That piece and every later one start too late.

So the pieces from `first` up to `stop`, not counting `stop`, are the ones that join. If `first` equals `stop`, there are none, and the new interval becomes a piece of its own.

The picture below runs the same example, one call per step. Watch the last row of the number line: the green cells are the numbers added to the total.

<figure data-figure="absorb-the-touched"></figure>

### Why it's correct

Before each add, the pieces are disjoint and the total is the sum of their lengths. The add replaces every piece that shares a number with the new interval, so the pieces are disjoint again. The total changes by the same amount as the lengths. So it is right after every add, and `count` only returns it.

A near-miss is to search for the first piece that starts at `left` or later. The piece before it may start earlier and still reach past `left`. Add 1 to 5, then 4 to 8: that search misses 1 to 5, and 4 and 5 are counted twice. The test `chain-overlaps` catches this.

Pieces that only touch, such as 8 to 10 and 11 to 12, can stay apart. They share no number, so their lengths still add up correctly.

### Cost

Say `n` intervals have been added. Each add makes at most one piece, so there are never more than `n`. The two searches take O(log n). One add may replace many pieces, but a piece is replaced only once, so over all the adds that comes to at most `n`.

Putting a piece into a list shifts everything after it. So one add is O(n) in the worst case, though the shift is very fast. A balanced tree that keeps its keys in order avoids the shift, and an add is then O(log n) on average. `count` is O(1), and the space is O(n).
