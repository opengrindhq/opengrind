## Track the biggest so far and the smallest to come

Whether an element is a pivot depends on every other element. A value can beat its whole left side and still fail because of one small value near the end.

The simplest way is to take each index and look at all the others. That is correct, but 100,000 values need up to 10 billion looks. The time is O(n²), which is too slow.

Look at what one test really needs. The left side is all smaller when its **biggest** value is smaller. The right side is all greater when its **smallest** value is greater. The picture below shows both for index 3.

<figure data-figure="two-numbers"></figure>

**So each index needs only two numbers: the biggest value before it and the smallest value after it.** The next index needs almost the same two. We can carry them along instead of finding them again.

### The smallest value after each index

A walk from the left hasn't seen the values after it yet. So prepare those answers first, walking from the right.

Let `suffix_min[i]` be the smallest value from index `i` to the end. It is the smaller of `nums[i]` and `suffix_min[i + 1]`. The picture below fills it for the first example. Watch the 1 at index 2: once it is found, it is copied into every box to its left.

<figure data-figure="from-the-right"></figure>

The smallest value **after** index `i` is then `suffix_min[i + 1]`. `suffix_min` has one extra box at the end, holding infinity. With it, the last index has a right side that always passes.

### The walk

Now walk from the left and keep the biggest value so far in `left_max`. Index `i` is a pivot when `left_max < nums[i] < suffix_min[i + 1]`. Return the first one that passes. If the walk ends, return -1.

The picture below tests each index of the first example. Watch which side makes each one fail.

<figure data-figure="walk"></figure>

The biggest value so far is called the prefix maximum, and the smallest value to come is the suffix minimum. The first needs only one variable, because the walk goes the same way it grows. The second grows from the right, so it has to be stored.

### Why it is right

The biggest value before an index is below it exactly when all of them are. The same holds for the smallest value after it. So the test passes for pivots and nothing else. We go from left to right and stop at the first pass, so the answer is the leftmost pivot.

### Near misses

- **Checking only the next element on the right.** On `[3, 4, 1, 2, 5]` the 3 is followed by a 4, so this returns 0. But 1 and 2 come later. The answer is 4.
- **Keeping the last pivot instead of the first.** On `[1, 2, 3, 4, 5]` every element is a pivot. This returns 4, but the answer is 0.
- **Starting `left_max` at 0.** On `[-3, -7, 0, 4, 2, 9]` the 0 at index 2 is a pivot, but it is not above 0. This returns 5. Start below every possible value.

### Cost

One pass fills `suffix_min` and one pass tests the indices. Each step is constant work, so the time is O(n). The array of `n + 1` values makes the space O(n).
