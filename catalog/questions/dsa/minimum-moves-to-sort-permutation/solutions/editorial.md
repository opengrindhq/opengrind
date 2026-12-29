## Longest run of values in order

It is easy to sort the array with too many moves. The hard part is to know which values never have to move.

One way is to try every set of values to leave alone. But `n` values have 2ⁿ such sets, far too many. So let's find out what the values we leave alone must look like.

### What can be left alone

In the fourth example, `[2, 5, 3, 1, 4, 6]`, the values 2, 3, 4 and 6 already rise from left to right. It is tempting to leave all four and move only 1 and 5. The picture below tries that. Watch the 6 when the 5 moves.

<figure data-figure="left-alone"></figure>

A moved value lands at the front or at the end, never in the middle. So in the sorted array, the values we left alone sit side by side. That gives two rules for them:

- They are **consecutive values**, such as 2, 3, 4, with no number missing.
- They already appear in that order in `arr`, because values left alone never pass each other. Other values may stand between them.

Any run of values that follows both rules works. Move the smaller values to the front, from the largest down to 1. Move the bigger values to the end, from the smallest up to `n`. Each one moves once, and the array is sorted.

So the fewest moves is `n` minus the length of the longest such run.

### Find the longest run

We need to know if each value stands to the right of the value before it. Store the position of every value in a list `pos`, so that `pos[v]` is where `v` sits. Then walk the values from 1 to `n`:

- If `pos[v - 1] < pos[v]`, then `v` joins the run, which grows by 1.
- Otherwise `v` starts a new run of length 1.

The picture below runs this on the same example. Watch the arrow: when it points right the run grows, and when it points left the run breaks.

<figure data-figure="chain"></figure>

The longest run is 2, 3, 4. The other three values move, so the answer is 6 − 3 = 3.

### Why nothing is missed

A break is final. If 5 stands to the left of 4, no run can hold both, so no run can cross that point. The walk cuts the values at every break and measures every piece between two breaks. The longest piece is the longest run.

The usual mistake is to look for the longest increasing subsequence of `arr`. That is the longest set of values that rise from left to right, and it may skip numbers. On `[1, 3, 2, 4]` it has 3 values, such as 1, 2, 4, which promises 1 move. But the skipped 3 can't get back between 2 and 4, so the real answer is 2.

### Cost

One pass fills `pos` and one pass walks the values, so this is O(n) time. The list `pos` holds one position for each value, which is O(n) space.
