## Extend a run from every start

The array never ends, so you can't list every run. But the sequence repeats. A run that starts in the third copy is the same as one that starts in the first.

So only the `n` positions of `nums` matter as starts. From each one, walk right and add values, going back to the front of `nums` at its end. Stop when the sum reaches `target`. Every value is positive, so walking further can't bring the sum back down.

The picture below runs this on `nums = [3, 1, 2, 4]` with `target = 17`. Some walks hit 17 exactly. Others jump over it.

<figure data-figure="every-start"></figure>

It is correct, because every start gets its only possible run. But a walk can be very long. If `nums` is all ones and `target` is a billion, one walk takes a billion steps, and there can be 100,000 starts. That is O(n × target) time and O(1) space.

## Full copies plus a sliding window

Those long walks add the same values over and over. The picture below writes down the running sums of all four walks. Watch the fourth column.

<figure data-figure="sums-repeat"></figure>

The insight: any `n` neighbours add to the total of `nums`, wherever they start. So a full copy can come off the front of a long run. The rest is still a run in the sequence, `n` values shorter.

Take off as many copies as fit. Divide `target` by the total:

- `full` is how many whole copies fit. They cost `full × n` values.
- `rest` is the remainder, what is left over. It is smaller than the total.

Now find the shortest run that adds to `rest`. It adds to less than one copy, so it has fewer than `n` values. Two copies of `nums` side by side hold every such run, even one that crosses the end.

To search them, keep a window: a run from `left` to `right`, with its running sum. Take in the next value on the right. While the sum is above `rest`, drop the left value. If the sum is then exactly `rest`, measure the window. In the picture below, watch the grid fill one column at a time.

<figure data-figure="window"></figure>

This is called a sliding window. The best run for 7 is 4, 3. One full copy goes back on, and the answer is 4 + 2 = 6.

### Why nothing is missed

Each step settles every run that ends at `right`.

- **Longer than the window:** they add to more than `rest`. Taking in later values only makes them bigger, so a dropped value never has to come back.
- **Shorter than the window:** they add to less than the window, which is at most `rest`.

So at most one run can hit `rest` at each end, and the window is it. This needs every value to be positive.

### The traps

Two copies are enough for the remainder, not for the whole target. The picture below searches them for the target itself, with `nums = [1, 2, 3]` and `target = 18`.

<figure data-figure="two-copies"></figure>

In that example the total is 6, so `rest` is 0. Nothing is left to find, and the answer is just the full copies: 3 × 3 = 9. The code returns this before it searches.

If no window ever hits `rest`, `best` is still -1 and so is the answer. With `nums = [7]` and `target = 10`, the remainder is 3. The window takes in a 7, goes above 3, and drops it again.

The total can reach 10 billion, which is too big for a 32-bit integer. The C++ and Java versions keep it in 64 bits.

### Cost

Adding up `nums` takes `n` steps. In two copies, each value comes into the window once and leaves at most once, so that is at most `4n` moves. The time is O(n), however large the target is.

Building the doubled array takes O(n) space. Reading `nums[i % n]` instead brings that down to O(1). The Python version builds it. The others read it that way.
