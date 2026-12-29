## Check each index

Testing a value against its two neighbours is easy, but a pivot makes a claim about the whole list. One small value far to the right is enough to break it.

So take the values one at a time and check both sides in full. We don't need to remember every value on a side. If a value is greater than the largest on its left, it is greater than all of them. If it is smaller than the smallest on its right, it is smaller than all of them.

The picture below runs this on `[2, 4, 1, 3, 5]`. Row `i` of the grid shows the values scanned to test index `i`: the left side in blue, the right side in orange.

<figure data-figure="scan-both-sides"></figure>

This is correct, and it goes from left to right, so the first value that passes is the leftmost pivot. But look at two rows next to each other. They hold almost the same values, and each row was scanned from scratch.

With `n` values, each test looks at `n - 1` others. That is O(n²) time and O(1) space. For 100,000 values it can mean 10 billion looks, which is too slow.

## Running maximum and suffix minimum

Each test needs only two numbers: the largest value on the left and the smallest on the right. When we move one index along, each side changes by a single value. So we can carry these numbers along instead of scanning again.

The left number is easy. Walk forward and keep `left_max`, the largest value passed so far.

The right number is about values we haven't reached yet. So collect it first, by walking backward. The smallest value from index `j` to the end is either `nums[j]` or the smallest from `j + 1` to the end. Watch each box take the smaller of those two.

<figure data-figure="smallest-from-here"></figure>

Now walk forward. In the picture below, each value is a pile of squares. The blue line is `left_max`, and the orange line is the smallest value on the right. A pivot must rise above blue and stop below orange.

<figure data-figure="walk"></figure>

Every test is now two comparisons. A largest value kept along the list is called a prefix maximum. The smallest from each index to the end is a suffix minimum.

### Why it's correct

The two numbers are the strictest value on each side, so passing them means passing every value. The forward walk stops at the first value that passes, which is the leftmost pivot.

An empty side must always pass. `left_max` starts at -1, below every possible value. The extra last box of `suffix_min` is infinity, or the largest integer in C++ and Java. Starting `left_max` at 0 looks harmless, but on `[0]` it rejects the 0 and returns -1.

Both comparisons are strict. With "at least" in place of "greater", `[7, 7, 7, 7]` would return 7, but it has no pivot.

### Cost

One backward pass and one forward pass, with constant work at each index, take O(n) time. The array `suffix_min` holds `n + 1` numbers, so the space is O(n).
