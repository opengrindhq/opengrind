## Try every run

It is easy to see that a list is out of order. It is harder to say where the trouble starts and ends. In `[2, 6, 4, 5, 3, 7]`, the 4 and the 5 look out of place, yet they are already where they belong.

The simplest way is to try every run. Sort a copy of the list and call it the target. Then sort one run at a time, and check whether the list now matches the target. Keep the shortest run that does.

In the picture below, the grid has a cell for every run: its row is the start and its column the end. Each step fills one row.

<figure data-figure="every-run"></figure>

No run that could be the answer is skipped, so this is correct. But `n` positions make about n²/2 runs, and each one costs a sort and a check. That is O(n³ log n) time and O(n) space, far too slow for 10,000 numbers.

## Sort a copy, then compare

The target already knows the answer. If a position holds the same value in both lists, and so does everything before it, no sort needs to touch it. The same is true from the other side.

So the run goes from the first position that differs to the last one. The picture below steps in from each side until it meets a difference. Watch the 4 and the 5: they match the copy, but they stand inside the run, so they count.

<figure data-figure="compare"></figure>

A list already in order has no difference at all. The step in from the left then reaches the end, and the answer is 0.

The sort takes O(n log n) time, and the comparing only O(n). The copy takes O(n) space.

## Scan with a running maximum and a running minimum

We only need the two ends, and we can find them without sorting. **Take any two values where the larger one comes first. Both must be in the run.** If either stayed outside, the larger would still stand before the smaller.

So the right end is the last position with a larger value somewhere before it. We don't have to look back at them all. The largest value so far is enough: if that isn't larger, nothing is.

The picture below scans from the left and draws that largest value as a blue line. A column that is below the line when the scan reaches it must be in the run.

<figure data-figure="right-end"></figure>

This scan marks the 4, the 5 and the 3, but never the 6. The 6 is the reason the others are marked. The left end is the first position with a smaller value somewhere after it, and only a scan from the right can see that.

So scan back, keeping the smallest value so far. Now a column that is above the line when the scan reaches it must be in the run.

<figure data-figure="left-end"></figure>

### Why it is enough

Both ends have to be in the run, so nothing shorter works. This run also works. No value left of it has a smaller one after it. No value right of it has a larger one before it. So once the run is sorted, it fits between the two sides.

### Where it goes wrong

- **One scan for both ends.** On `[1, 2, 3, 6, 4, 5]`, the scan from the left marks only the 4 and the 5. It returns 2, but the 6 has to move too, so the answer is 3.
- **Treating equal values as out of place.** On `[1, 2, 2, 2, 1]`, the first 1 equals the last one and can stay. A scan back that uses `>=` pulls it in, and returns 5 where the answer is 4.

### Cost

Each scan looks at every position once, so this is O(n) time. We keep two values and two positions, so it is O(1) space. Keeping an extreme while you scan is called a running maximum or a running minimum.
