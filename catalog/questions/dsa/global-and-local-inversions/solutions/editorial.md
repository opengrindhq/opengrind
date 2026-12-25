## Count both kinds of inversion

Two totals must match, and one of them covers every pair of positions. The plain way is to compute both.

Compare each value with every value after it. When the earlier one is bigger, add one to the global count. When the two are also neighbours, add one to the local count too. At the end, compare the counts.

The picture below runs this on `[2, 0, 1, 3]`. Each cell of the grid is one pair, and the pairs of neighbours are marked "near". Watch which cells make both counts grow, and which make only one grow.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 100,000 values make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

The picture also shows something useful. A local inversion is always a global one, so it never makes a difference between the counts. Only an out-of-order pair that isn't "near" does.

## Check each value against the largest before it

So we can stop counting. The counts match exactly when no pair two or more places apart is out of order. One such pair is enough to answer `false`.

There are still billions of those pairs. Take one later value and look at everything two or more places before it. If the largest of those values is smaller than it, all of them are. If the largest is bigger, we have found an out-of-order pair. So one comparison settles them all.

Walk the array and keep the largest value so far, called a running maximum. At position `i`, first take in `nums[i]`, then compare the largest with `nums[i + 2]`. In the picture below, each comparison settles one column of the grid.

<figure data-figure="walk"></figure>

No blank cell is left, so every out-of-order pair is a pair of neighbours. The answer is `true`.

### Why the largest is carried along

It is tempting to compare only `nums[i]` with `nums[i + 2]`. That misses pairs three or more places apart. The picture below runs the walk on `[1, 0, 4, 2, 5, 3]`. Watch the last step: the 3 is compared with a 4 that was met earlier.

<figure data-figure="far-pair"></figure>

Without the largest value so far, the last step would compare 2 with 3 and see nothing wrong. The test `gap-three-trap`, `[2, 0, 3, 1]`, fails that version too.

Checking only neighbours also fails. In `[2, 1, 0]` each neighbour pair is out of order by just one, yet 2 also comes before 0.

### Cost

The walk makes at most `n - 2` comparisons, so it takes O(n) time. It keeps one number, so it takes O(1) space. An array of one or two values has no far pair, so the loop never runs and the answer is `true`.

### Another way to say it

The values are exactly 0 to `n - 1`, so each has a home: the position equal to it. The counts match exactly when every value is at most one place from home.

Suppose a value is two or more places left of its home. Then at least two smaller values must come after it, and only one of them can be its neighbour. The same holds in mirror image for a value too far right. If every value is within one place, a value two or more places later is never smaller.

That gives a second O(n) check: `abs(nums[i] - i) <= 1` for every `i`. It needs the array to be a permutation. The running maximum does not.
