## Walk the gaps

The list shows which numbers are there. We are asked for one that isn't, and the list never says where it is.

The simplest way is to look between neighbours. Between 3 and 8 lie 4, 5, 6 and 7. That gap holds `8 - 3 - 1 = 4` missing numbers, so we can count a gap without listing it.

Go from left to right. If a gap holds at least `k` missing numbers, the answer is inside it, `k` above its lower value. Otherwise take the gap off `k` and move on. If the gaps run out, the answer is `k` above the last value.

The picture below walks `nums = [1, 2, 3, 5]` with `k = 2`.

<figure data-figure="walk"></figure>

There the list ran out. In `nums = [2, 3, 8, 15]` with `k = 4`, the walk stops early, inside a gap.

<figure data-figure="walk-inside"></figure>

This is correct, because no missing number is passed without being counted. The walk may visit every neighbouring pair, so it takes O(n) time. It uses O(1) space. For 50,000 values that is fast enough, but we can look at far fewer.

## Skip most of the gaps

One value can tell us how many numbers are missing on the way to it. From `nums[0]` up to `nums[i]` there are `nums[i] - nums[0]` steps, one number at a time. Of those, `i` land on list values. The rest land on missing numbers.

So the count is `nums[i] - nums[0] - i`. The picture below works it out for the value 8 in `nums = [2, 3, 8, 15]`.

<figure data-figure="count-at"></figure>

Now do that for every position. Can the count go down?

<figure data-figure="never-drops"></figure>

We want the first position whose count is `k` or more. Look at the one in the middle:

- If its count is less than `k`, the answer is above its value. That position and all before it are ruled out.
- Otherwise the answer is below its value. This position may be the first to reach `k`, but no later one can be.

Either way, about half of the positions go. This is binary search. In the picture below, `k` is 4. Watch how much one count crosses out.

<figure data-figure="halve"></figure>

### From the position to the answer

The search ends with `lo` list values below the answer. One of them is `nums[0]`, where we start, so we pass `lo - 1` more on the way up. We also count `k` missing numbers. The answer is `nums[0] + k + (lo - 1)`.

<figure data-figure="add-back"></figure>

### Two traps

**Starting `hi` on the last position.** The list can run out before `k` missing numbers do. So `hi` must start just past the end, as below.

<figure data-figure="past-last"></figure>

With `hi` on the last position, this same search returns 5, which is in the list. On `nums = [2, 3, 4]` with `k = 5`, it returns 8 instead of 9.

**Counting from 1.** Numbers below the first value never count. On `nums = [5, 9]` with `k = 2`, counting from 1 gives 2. The missing numbers are 6, 7 and 8, so the answer is 7.

### Cost

Each step halves the positions left, so the search takes O(log n) time. A list of 50,000 values needs at most 16 counts. It keeps only a few variables, so it uses O(1) space.
