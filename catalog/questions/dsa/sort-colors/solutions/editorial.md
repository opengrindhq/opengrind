## Pick the smallest each time

We know which value belongs at the front: the smallest one. We don't know where it is in the list.

So look for it. Find the smallest value in the whole list and swap it into position 0. Then find the smallest of the rest and swap it into position 1, and so on. This is selection sort.

The picture below fills one position at a time. Watch the grid beside the list. It has a cell for every look at a later position.

<figure data-figure="each-spot"></figure>

It is correct for any list of numbers. But it takes about n² / 2 looks, so it is O(n²) time, with O(1) extra space. It also ignores the one thing that makes this list easy: there are only three values.

## Count each value, then write the list

Two 0s can't be told apart. So the sorted list depends only on how many of each value there are.

Go through the list once and count the 0s, 1s and 2s. Then write that many 0s, then the 1s, then the 2s, over the old values. This is counting sort. The picture below starts after the counting, and each step writes one value.

<figure data-figure="rewrite"></figure>

Overwriting loses nothing, because every old value is already in the counts. The time is O(n), and three counters are O(1) space.

It goes through the list twice, once to count and once to write. A common follow-up asks for a single pass.

## Three zones in one pass

One look at a value already tells us which group it belongs to. So we can put it there at once, if we know where each group ends.

Keep three positions. Everything before `low` is a 0. Everything from `low` up to `mid` is a 1. Everything after `high` is a 2. The values from `mid` to `high` have not been looked at yet.

Each step looks at the value at `mid`:

- **A 0** swaps with the value at `low`. Both `low` and `mid` move on.
- **A 1** is already in the right place. Only `mid` moves on.
- **A 2** swaps with the value at `high`, and `high` moves back. `mid` stays.

In the picture below, watch the bracket. It covers the values not looked at yet, and it loses one position at every step.

<figure data-figure="three-zones"></figure>

This is known as the Dutch national flag method, or three-way partitioning.

### Why mid moves after one swap and not the other

When there are 1s, a swap with the front brings back the first of them, which `mid` has already passed. If there are no 1s yet, `low` and `mid` are the same position and the 0 swaps with itself. Either way, `mid` can move on.

A swap with the back brings in a value nobody has looked at. It could be a 0, a 1 or a 2, so `mid` stays to look at it.

Moving `mid` there anyway is the usual bug. The picture below runs it on `nums = [1, 2, 0]`. The 0 comes in from the back and is never looked at, so the list ends as 1, 0, 2.

<figure data-figure="skipped-check"></figure>

The loop must also run while `mid <= high`, not `mid < high`. When the two meet, one value is still unknown. On `nums = [1, 0]`, stopping there leaves the 0 at the end.

### Cost

Every step takes one value out of the unknown stretch, so `n` values take `n` steps. Each step is one look and at most one swap. That is O(n) time in a single pass. Only three positions are stored, so the extra space is O(1).
