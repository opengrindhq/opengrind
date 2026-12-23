## Check every subarray

What's hard here: many subarrays can end at the same place, and some of them have too few different values while others have too many. You have to count the ones in between.

The direct way is to try every start. Stretch the subarray to the right one number at a time, and keep a set of the values seen. Add one whenever the set holds exactly `k` values. Once it holds more, stop: every longer subarray holds those values too.

The picture below does this on the first example, with `k = 2`. The grid has a cell for every subarray: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-start"></figure>

No subarray that could count is skipped, so the answer is right. But the stop may never come. With 20,000 copies of one number and `k = 1`, there are about 200 million subarrays, and all of them count. That is O(n²) time. The set can grow to `k + 1` values, so it is O(n) space at worst.

We need to count many subarrays in one step.

## Count at most k, then subtract at most k minus one

"Exactly `k`" is awkward to count, but "at most `k`" is easy. If a subarray has at most `k` different values, then cutting numbers off its front never adds a new value. So it still fits.

Fix the place where subarrays end, `right`. Find the earliest start that fits, `left`. Then every start from `left` to `right` fits too. That is `right - left + 1` subarrays, the width of the window, counted in one step.

To keep `left` right, store how many copies of each value the window holds:

1. Move `right` one place and count its number.
2. While there are more than the allowed number of different values, lower the count of the number at `left` and move `left` on. Remove a value when its count reaches 0.
3. Add the window's width to the total.

This is a sliding window. Now run it twice, because every subarray with at most `k` different values has either exactly `k` or at most `k - 1`:

**exactly k = (at most k) − (at most k − 1)**

The picture below makes both passes over the same grid. The first colours blue every subarray with at most 2 different values. The second strikes out those with at most 1. Watch what is left in each column.

<figure data-figure="two-passes"></figure>

The first pass counts 8 and the second counts 5, so the answer is 3.

### Why nothing is missed

`left` only moves when the window has too many different values. Stretching such a subarray to the right never fixes it, so a start that failed is finished for good. So `left` is always the earliest start that fits. Everything the second pass counts was also counted by the first, so the subtraction takes away exactly the subarrays with too few values.

### The trap: adding one for each end

It is tempting to use one window and add one whenever it holds exactly `k` different values. The picture below runs that on `nums = [1,1,2]` with `k = 2`.

<figure data-figure="one-per-end"></figure>

The code returns 1, but the answer is 2. Both `[1,1,2]` and `[1,2]` end at the 2. One window finds the earliest start, not how many starts work. The second pass supplies the missing half: where the starts with too few values begin.

### Cost

In each pass, a number joins the window once and leaves it at most once. Two passes are still O(n) time. The counts need at most one entry for each different value, so it is O(n) space.
