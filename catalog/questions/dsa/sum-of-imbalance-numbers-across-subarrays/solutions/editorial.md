## Sort every subarray and count the gaps

An imbalance is about sorted order, but a subarray is not sorted. Add one number to it, and that number can land anywhere in the order.

The simplest way is to sort each subarray from scratch. Then look at the jump from each value to the next, and count the jumps bigger than 1.

The picture below does this for the fourth example. The grid has a cell for every subarray: its row is where the subarray starts, and its column is where it ends.

<figure data-figure="sort-each"></figure>

This is correct, because it does what the question says. But look at two cells side by side in one row. Their subarrays differ by a single number, and we sort all the others again.

An array of 1,000 numbers has about 500,000 subarrays. Sorting each one takes O(n³ log n) time in all, which is too slow. The sorted copy takes O(n) space.

## Grow each subarray and count its gaps as values arrive

Picture a row with one box for each possible value. Fill a box when its value is in the subarray. Filled boxes that sit side by side form a block.

The row is already in sorted order. Inside a block, each value is 1 more than the last, so no pair counts. A pair counts only when it jumps over a hole from one block to the next. **So the imbalance is the number of holes between blocks.**

A new value can change that number only through the two boxes beside it:

- Both are empty: the value starts a block, and there is one more hole.
- One is filled: the value joins that block, and nothing else changes.
- Both are filled: the value fills the hole between two blocks, so there is one hole fewer.

So we fix a start, grow the subarray one number at a time, and never sort. The picture below runs this on the fourth example, with the new value in blue. Watch the fourth step: the 3 lands between 2 and 4, and the last hole closes.

<figure data-figure="grow"></figure>

### Counting the holes

The code keeps two counts. `distinct` is how many different values are present. `adjacent` is how many touching pairs there are: values `v` where `v + 1` is present too.

In sorted order, `distinct` different values make `distinct - 1` neighbouring pairs. Each pair either touches or has a hole in it. So the holes are `distinct - 1 - adjacent`.

A repeated value sits beside its equal in sorted order. That pair is 0 apart, so it never counts. The picture below runs the third example, `[1, 3, 1]`. When the second 1 arrives, its box is already filled, so both counts stay as they are.

<figure data-figure="repeat"></figure>

### Look at both sides

A touching pair is completed by whichever of its two values arrives second. That can be the lower one or the higher one, so the code must check both boxes. Checking only the box above goes wrong on `[1, 2]`, as the picture below shows.

<figure data-figure="one-side"></figure>

### Cost

Each start grows through at most `n` ends, and each step looks at two boxes. That is O(n²) time, about 500,000 steps for 1,000 numbers. The row of boxes is cleared once for each start and holds `n + 2` entries, so the space is O(n). The two spare boxes, at 0 and `n + 1`, stay empty. They let the code look below 1 and above `n` with no special case.
