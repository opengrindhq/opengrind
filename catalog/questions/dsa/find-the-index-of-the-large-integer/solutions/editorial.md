The larger value is easy to spot when you can see the array. Here you can only ask which of two sums is larger, and you may ask 20 times.

The simplest plan compares index 0 with index 1, then with index 2, and so on. The first index that compares larger is the answer. If index 1 is smaller, or if none is larger, the answer is index 0.

This is correct, but each comparison rules out only one or two cells. When the larger value is last among `n` values, it takes `n - 1` comparisons. On `long-run-ones`, 28 values need 27, and the limit is 20. That is O(n) comparisons and O(1) space.

## Keep the side with the larger sum

A comparison can weigh many cells at once, so let it.

Split the array into a left side and a right side of the same length. All the values are equal except one. So the two sums would be equal too, if not for the larger value. The side that holds it has the larger sum, and the whole other side is ruled out.

The part that is left has the same shape: equal values and one larger one. So split it again. The picture below does this on the third example. `lo` and `hi` are the ends of the range that can still hold the answer.

<figure data-figure="walk"></figure>

Three comparisons settle eight cells. Because each one cuts the range in half, this is a binary search. It searches by sums, so nothing needs to be sorted.

### One cell left over

A range of odd length has a middle cell that fits on neither side. Leave it out of both sums. The comparison now has three possible results, and each one tells us where to look.

<figure data-figure="middle"></figure>

A range of even length has no middle cell. One side must hold the larger value, so its sums are never equal.

### Why it never misses

The larger value is always between `lo` and `hi`. That is true at the start, when the range is the whole array. Each comparison crosses out only cells that can't hold it: the side with the smaller sum, the middle cell when the sums differ, and both sides when they are equal. So when one cell is left, it holds the larger value.

Stop there, without another comparison. One cell has no sides, so the call would get an empty range and fail.

### The trap: the middle on one side

It is tempting to give the middle cell to the right side. On `skip-trap` that weighs two cells against three, and compareSub refuses the call.

<figure data-figure="lopsided"></figure>

The proof needs sides of the same length. With an extra cell on one side, a larger sum may only mean more cells.

### Cost

Each comparison leaves at most half the range. An array of 500,000 values is down to one cell after at most 18 comparisons, within the limit of 20. That is O(log n) comparisons. We store only the two ends of the range, so space is O(1).
