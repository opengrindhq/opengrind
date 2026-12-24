## Sort, then compare neighbours

The answer is about neighbours in increasing order, but the list comes in any order. Two values far apart in `nums` may be neighbours on the line.

The simplest way is to sort first. Then neighbours sit side by side, and one pass measures every gap.

The picture below does this on the fourth example. Watch the shaded stretch: a gap is an empty stretch of the line.

<figure data-figure="ordered-scan"></figure>

This is correct, because every pair of neighbours is measured. But sorting takes O(n log n) time, and the question asks for O(n). The sorted copy takes O(n) space.

Sorting also does more than we need. It puts every value in its exact place, even the ones packed closely together. We only want the largest gap.

## Split the range into equal buckets

Can we rule out most gaps before measuring them? We can, if we know how large the answer must be.

The picture below works that out without sorting. Eight values leave 7 gaps, and together they fill the distance from 2 to 23. That is 21, so the average gap is 3. The largest gap can't be below the average.

<figure data-figure="even-steps"></figure>

So cut the line into pieces 3 wide, called buckets. Values are whole numbers, so two in the same bucket differ by 2 at most. The largest gap always runs from one bucket to a later one.

For such a gap, only two values of each bucket matter: its smallest and its largest. Nothing needs sorting inside a bucket.

First, fill the buckets. Subtracting the smallest value and dividing by the width gives a value's bucket at once. In the picture below, watch the second 3 arrive last and change nothing.

<figure data-figure="fill"></figure>

Then walk the buckets from left to right. At each one that has values, subtract the last value seen from its smallest value.

<figure data-figure="walk"></figure>

The largest gap is 6, from 17 to 23. Putting values into equal ranges like this is the idea behind bucket sort. Here the last step, sorting inside each bucket, isn't needed.

### Why nothing is missed

Every gap is either inside a bucket or between two buckets that have values, with only empty ones between them. The first kind is smaller than the bucket width, and the answer is at least that width. The walk measures all of the second kind.

The empty buckets matter. Comparing each bucket only with the one right after it misses every gap that crosses an empty one. On `nums = [0, 2, 3, 10, 11]` that mistake returns 1, but the answer is 7.

### The width

The width is the range divided by `n - 1`, rounded up. Rounding up is safe: gaps are whole numbers, so the largest is at least the average rounded up.

Rounding down can give a width of 0. In `nums = [4, 2, 3, 3, 2, 5, 4]` the range is 3 and there are 6 gaps, so `3 // 6` is 0, and the next division fails. If all the values are equal, even rounding up gives 0, so return 0 before dividing.

### Cost

One pass finds the smallest and largest values, one fills the buckets, and one walks them. There are at most `n` buckets, because `n - 1` of them already cover the range and the largest value may need one more. So this is O(n) time and O(n) space.
