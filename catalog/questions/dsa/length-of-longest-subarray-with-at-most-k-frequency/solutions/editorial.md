## Check every subarray

One value may repeat all over the array, and we don't know where the longest good subarray begins. The direct answer is to try every start.

From each start, add one value at a time on the right and count it. Stop when a count goes over `k`. Every longer subarray from that start holds the same copies, so all of them are bad too. Keep the longest good length.

The picture below does this on the first example, with `k = 2`. The grid has a cell for every subarray: its row is the start, its column the end.

<figure data-figure="every"></figure>

Every good subarray is measured, so the answer is right. But when most starts reach far to the right, we count about n²/2 values. That is O(n²) time, about 5 billion steps for 100,000 values, and O(n) space for the counts.

Look at the blue rows. Each new start counts values that the start before it already counted.

## Keep counts and drop from the left

The insight: adding values never lowers a count, so a start that has gone bad stays bad. We can leave it behind for good.

So keep one subarray, from `left` to `right`, and call it the window. Keep `counts`, a map from each value to its copies in the window.

1. Move `right` one place and count the new value.
2. While that value's count is over `k`, drop the value at `left`: lower its count and move `left` on.
3. The window is good again, so compare its length with the longest so far.

Only the new value's count went up, so it is the only one to check.

In the picture below, each step settles one whole column: every subarray with the same end. Watch the third 4 arrive. One 4 has to go, and the 1 can stay.

<figure data-figure="window"></figure>

This technique is called a sliding window.

### Why nothing is missed

For each end, the window begins at the first start that is still good. An earlier start is bad, so it is crossed out. A later start gives a shorter subarray, in grey. So the window is the longest good subarray for each end, and the longest window is the answer.

### The trap: dropping only one value

The leftmost value may not be a copy of the one that is over `k`. The next picture shows this on `[1, 2, 2, 3, 2]` with `k = 1`. Watch the red count: the first drop doesn't change it.

<figure data-figure="drops"></figure>

Now the same array with an `if` in place of the `while`. The window stays bad, and the code measures it.

<figure data-figure="one-drop"></figure>

It returns 3, but the answer is 2.

Another slip is to move `left` past the previous copy of the new value, as if `k` were 1. On `[1, 1, 1, 2, 3, 3, 1]` with `k = 2`, that returns 3. The answer is 5, `[1, 2, 3, 3, 1]`, which holds two 1s and two 3s.

If no value has more than `k` copies in the whole array, nothing is ever dropped. The answer is then the length of `nums`.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each value joins the window once and is dropped at most once, so the time is O(n). The map can hold every different value, so the space is O(n).
