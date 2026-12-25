## Check every value as the smallest

Every number can move, and the target they should all become is yours to choose. Trying every target looks endless.

Look at one group instead, and only at its two ends. The smallest value can move up by `k`. The largest can move down by `k`. So they can meet when the largest is at most `2 * k` above the smallest. We call `2 * k` the span. Aim `k` above the smallest, and every value in between can land there too.

A subsequence keeps its order, but these values all end up equal, so order changes nothing. We may pick any elements we like, and we may sort.

After sorting, take each value as the smallest of its group and walk right. Count values until one is more than the span above it. Later values are no closer, so stop there.

The picture below runs this on `[1, 10, 2, 9, 3, 8]` with `k = 1`, so the span is 2.

<figure data-figure="every-start"></figure>

Each walk can reach the end of the list, so the time is O(n²). With 100,000 equal values that is about 5 billion comparisons. The space is O(1) beyond what the sort uses.

## Slide a window over the sorted values

The walks repeat work. In the picture, the walks from 1, 2 and 3 pass over the same values and all stop at the 8.

So keep one group and carry it along. The group is a window, the values from `left` to `right`. Let the next value in at `right`. While it is more than the span above the value at `left`, drop that smallest value. This is a sliding window.

Watch the 8 arrive. It drops three values, and each one crosses out the rest of its row. Those windows are never measured.

<figure data-figure="window"></figure>

### Why nothing is missed

A value is dropped only when the new value is too far above it. Later values are at least as large, so they are too far as well. The dropped value has no group left to join, and `left` never moves back.

Dropping stops as soon as the window fits. So each window we measure is the largest group that ends at `right`, and we measure one for every `right`.

### The traps

**Allowing only `k`.** Both ends can move, so the limit is `2 * k`. On `[1, 5]` with `k = 2`, both values can become 3. The answer is 2, but a limit of `k` gives 1.

<figure data-figure="half-span"></figure>

**Forgetting to sort.** The check compares the newest value with the first one in the window. That works only when the first is the smallest. Unsorted, our example returns 5, and the answer is 3.

<figure data-figure="not-sorted"></figure>

**Dropping at exactly the span.** A gap of `2 * k` still fits. This matters most when `k = 0`: the span is 0, and equal values must still count together. The answer is then the most copies of one value.

### Cost

Sorting takes O(n log n) time. After that, each value enters the window once and leaves at most once, so the walk is O(n). The total is O(n log n). The window needs a few numbers, so the space is O(1) beyond what the sort uses. That can be O(n), as in Python.
