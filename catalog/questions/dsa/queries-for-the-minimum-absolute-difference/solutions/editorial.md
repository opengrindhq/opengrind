## Scan each window

The two closest values can sit anywhere in a window. In the first example, the window 0 to 4 holds 7, 2, 9, 2 and 6. Its closest pair is 6 and 7, at opposite ends.

Comparing every pair would find them, but sorting is simpler. In sorted order, the two closest values are always next to each other. Any value between them would be closer still.

So for each query, collect the different values in its window and sort them. Then keep the smallest gap between neighbours. If there is only one value, no gap is measured and the answer stays -1.

The picture below runs this on the first example. Watch the window: index 2 is read for the first query, then again for the second and the third.

<figure data-figure="each-window"></figure>

This is correct, but it reads every window from scratch. With `n` entries and `q` queries that takes O(q × n) time. For 100,000 entries and 20,000 queries, it can be 2 billion reads. The space is O(100), since a window holds at most 100 different values.

## Sweep by right end, track the last index of each value

Sorting was never the slow part. Values run from 1 to 100, so checking all of them in order takes 100 steps, however long the window is. What we need is a fast way to tell which values are inside it.

Say we have read the list up to index `r`, where a window ends. A value may have many copies so far, but only the last one matters. If any copy lies inside the window, the last copy does too, because it is further right and not past `r`.

The picture below reads the fourth example this way. Watch what happens when 3 and 7 come up a second time.

<figure data-figure="last-copy"></figure>

So one number for each value is enough: the last index where we read it. A value is inside the window from `l` to `r` exactly when that index is at least `l`.

This only works while we have read up to `r` and no further. So answer the queries in order of their right end. Then the walk over the list only moves forward, and each entry is read once. Moving through the list like this, and answering each query as we reach it, is called a sweep.

For each query, do three things:

1. Read on to index `r`, writing down the last index of each value.
2. Go through the values 1 to 100 in order, and skip those whose last index is before `l`.
3. Keep the smallest gap between one value inside the window and the next.

The picture below answers all four queries of the fourth example. Watch the value 7. It is outside the window 1 to 3, then comes back when a second 7 is read.

<figure data-figure="sweep"></figure>

### What goes wrong

- **Taking the queries as they came.** In the fourth example, the first query ends at index 5. By then 9, 7 and 4 were read at indexes 3, 4 and 5. The window 1 to 2 would count all three, though it holds only 3s.
- **Returning the answers in sorted order.** Sort the positions of the queries, not the queries themselves. Then write each answer at its own position.
- **Starting every last index at 0.** A value never read would then look as if it stood at index 0. Every window from index 0 would hold all 100 values. Start at -1.

### Cost

The walk reads each of the `n` entries once. Each of the `q` queries then checks 100 values. That is O(n + 100 × q) time, about 2 million steps at the largest size. Sorting the queries adds O(q log q), which is smaller, since log q is only about 14.

The order of the queries takes O(q) space, and the last indexes take 101 numbers.
