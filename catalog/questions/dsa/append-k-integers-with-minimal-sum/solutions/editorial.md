## Count up through the free numbers

The numbers we append are not given. We must find `k` positive numbers that are missing from the list, with the smallest sum.

Call a number **free** when it is not in `nums`. The best choice is the `k` smallest free numbers. Suppose we skipped one of those and appended a larger one instead. Swapping them would lower the sum.

So visit 1, 2, 3 and so on. A set, which answers "is this in the list?" at once, tells us whether to skip a number or append it. The picture below walks `nums = [2, 4, 5]` with `k = 3`.

<figure data-figure="count-up"></figure>

This is correct, but it visits numbers one by one. With `k` at 100 million, that is at least 100 million visits. It takes O(n + k) time, where `n` is the length of the list, and O(n) space for the set.

## Take whole gaps

Only the listed numbers get in the way. Between two of them, every number is free. So we can settle that whole gap in one step, with no visit to the numbers inside.

Sort the list and drop repeats. Keep `last`, the listed value we passed most recently, starting at 0. The gap before the next value `x` holds `x - last - 1` free numbers. Append all of them, or only as many as we still need.

### Adding up a gap

The numbers appended from a gap are consecutive, so one formula adds them. The picture below shows why, on `nums = [10]` with `k = 3`.

<figure data-figure="one-sum"></figure>

The sum is lowest plus highest, times how many, divided by 2.

### Walking the gaps

Now the same list as before, `[2, 4, 5]` with `k = 3`. Watch the pointers jump between blue numbers, and see what happens after 5.

<figure data-figure="gap-walk"></figure>

Gaps come in increasing order, so these are the same `k` smallest free numbers as before. If a gap holds more than we need, we append only its first ones and stop.

### Traps

**Stopping after the last gap.** On `[1, 2, 3]` with `k = 2`, there are no gaps at all. The answer is 4 + 5 = 9, from the numbers after the largest value.

<figure data-figure="no-tail"></figure>

**Ignoring the list.** Adding up 1 to `k` works only when none of those numbers is listed. On `[2, 4, 5]` with `k = 3`, it gives 1 + 2 + 3 = 6. But 2 is already there, and the answer is 1 + 3 + 6 = 10.

**Keeping repeats.** Between two equal values, `x - last - 1` is -1. Drop repeats first, or append only when the count is above 0. Our code does both.

**A small integer type.** The answer can reach about 5 × 10¹⁵, so C++ and Java need a 64-bit integer.

### Cost

Sorting takes O(n log n) time. The walk then does constant work for each value, however large `k` is. The sorted copy without repeats takes O(n) space.
