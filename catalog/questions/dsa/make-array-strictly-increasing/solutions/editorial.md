## Try every value that fits

Keeping a value costs nothing now, but it can block the values after it. So the obvious plan, to keep whatever fits, can get stuck.

The picture below runs that plan on `arr1 = [2, 1]` and `arr2 = [0]`.

<figure data-figure="keep-first"></figure>

We can't settle each value on its own, so we must track more than one way at once. How much of the past matters? Only the last value, because the next one has to be above it. Two ways that end in the same last value have the same future. Keep the one with fewer changes.

So walk through `arr1` with a map from each last value to the fewest changes that reach it. For each value there are two moves:

- **Keep it,** if it is above the last value. This costs nothing.
- **Change it** to any value in `arr2` above the last value. This costs one change.

The picture below runs this on the second example. Each box is one entry of the map. Watch how often an orange box already holds a count that is as good.

<figure data-figure="every-fit"></figure>

It is correct, because every legal choice is tried. If no last value is left, the answer is `-1`.

The map can hold every value of `arr2`, plus the current value. With both arrays 2,000 long, that is about 2,000 last values. Each tries up to 2,000 changes, at each of 2,000 positions: up to 8 billion tries. That is O(n × m²) time and O(m) space, where `n` and `m` are the lengths of `arr1` and `arr2`.

## Try only the smallest value that fits

Most of those tries are wasted. In the first example, the 5 can change to 2 or to 4 at the same cost. The picture below shows what each choice leaves open.

<figure data-figure="room"></figure>

That is the insight: **when a value changes, only the smallest value in `arr2` above the last one is worth trying.**

So each last value now has two moves at most. On the second example, five changes are tried instead of twelve.

To find that smallest value fast, sort `arr2` once and drop repeats. Then halve the sorted list until one place is left, which is called binary search.

The picture below runs the first example. Look at the third value, 3. The way with no changes hits a dead end, and one with a change wins.

<figure data-figure="smallest-fit"></figure>

Building the best result for each last value from the results one step before is called dynamic programming.

### Why nothing is missed

Take any answer that changes a value to something bigger than it needed to. Use the smallest value that fits instead. The count is the same, and every later value still fits. So some best answer uses only moves we try.

Three near-misses fail here:

- **Taking the first value in `arr2` that fits.** On `arr1 = [2, 0]`, `arr2 = [1, 0]`, that changes the 2 to 1 and nothing fits after it. It returns -1, but the answer is 2.
- **Starting the last value at 0.** On `arr1 = [0, 1, 2]`, `arr2 = [7]`, the 0 at the front then looks too small. It returns -1, but the answer is 0. Start below every possible value, at -1.
- **Allowing equal values.** On `arr1 = [1, 1]`, `arr2 = [1]`, that returns 0. The answer is -1.

### Cost

There are `n` positions with at most `m + 1` last values each, and every one needs one binary search. That is O(n × m × log m) time. At full size it is about 4 million searches of 11 steps or so. Sorting adds only O(m × log m). The sorted list and the map take O(m) space.
