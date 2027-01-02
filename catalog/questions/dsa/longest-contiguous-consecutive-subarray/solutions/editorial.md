## Check every window

The values of a run can come in any order. So comparing neighbours tells us little: `[4, 2, 3]` drops by 2 and then rises by 1, yet the whole array counts.

Call a stretch of neighbours a window. The simplest plan is to test every window. But how do we test one without sorting it?

Look at its smallest value, `lo`, and its largest, `hi`. Lay the integers from `lo` to `hi` out on a line. That gives `hi - lo + 1` places. Each value of the window fills one place, and no two share a place, because all values are distinct. So the window is a run exactly when it has as many values as there are places.

The picture below walks the fourth example, `[2, 4, 3, 6]`. Watch the line of integers: a window is a run when no place under the bracket is empty. The grid has a cell for every window. Runs turn green, and the others are crossed out.

<figure data-figure="every-window"></figure>

No window is skipped, so the answer is correct. But the bottom row shows the waste. Each window reads all its values again, though it has only one more than the window before it.

With 5,000 elements there are about 12.5 million windows, and about 20 billion values to read. That is O(n³) time. The space is O(1) if we scan each window in place. The Python code copies each window first, which takes O(n).

## Extend from each start

Going from one window to the next, only one value is new. It can lower the smallest value, raise the largest, or change neither. So we can keep `lo` and `hi` from the window before, and compare the new value with just those two.

Fix a start `i`, with `lo` and `hi` both equal to `arr[i]`. Then move the end `j` right, one element at a time. Update `lo` and `hi`, and run the same test. This is the running minimum and maximum of the window.

The picture below fills the same grid. Watch the bottom row: now each step reads a single value.

<figure data-figure="one-more"></figure>

### Why it's correct

`lo` and `hi` are always the true smallest and largest of the current window, since every value in it was compared with them once. The test is the same as before, and every window still gets it. So the longest run is found.

### Two slips to avoid

Don't leave a start when a window fails the test. In the picture, `[2, 4]` is missing 3, and the next value brings it. Code that stops there returns 2 on `[2, 4, 3, 6]`, but the answer is 3.

Set `lo` and `hi` again at each new start. If they are carried over, they describe elements outside the window. On `[5, 1, 9, 8, 7, 6]` the old smallest, 1, spoils every later window. That code returns 1, but the answer is 4.

### Cost

There are `n(n + 1)/2` windows, and each takes constant work: one value read and a few comparisons. That is O(n²) time, about 12.5 million steps for 5,000 elements. Only a few numbers are kept, so the space is O(1).
