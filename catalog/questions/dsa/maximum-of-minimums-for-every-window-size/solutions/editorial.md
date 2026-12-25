## Scan every window

The question asks for `N` answers, and each one covers many windows. A window's smallest value can sit anywhere inside it.

So start by measuring them all. Choose a start, then take in one more value at a time. Keep the smallest value so far, so a longer window needs no fresh search. For each size, keep the largest result.

The picture below does this on the fourth example. Each step fills one column of the grid, and each row is one size.

<figure data-figure="every-window"></figure>

No window is skipped, so the answer is right. But 10,000 values have about 50 million windows. That is O(n²) time. The list of best values takes O(n) space.

## Widest window for each value, then carry answers down

Look at the grid again. The same few values fill it, over and over. So turn the question round. Don't ask each window for its smallest value. **Ask each value for the widest window where it is still the smallest.**

There is one such window for each value, so there are only `N` to measure. In the picture below, watch how many cells stay blank.

<figure data-figure="widest-window"></figure>

### Fill the gaps

Some sizes got no value, and some got one that is too small. A longer size can fix both. Drop an end value from a window, and its smallest value can only stay or go up. **So the answer for size `k` is never below the answer for size `k + 1`.**

Go from the longest size to the shortest, and let each size take the larger of the two.

<figure data-figure="carry-down"></figure>

### Find where each window stops

A value's window runs until it meets a smaller value on either side. Searching outward from every value can cost O(n²) again. One pass can find every stop.

Keep the values that have not met their right stop yet. When a new value arrives, it ends every waiting value that is not smaller. What is left just before it is its own left stop.

<figure data-figure="find-edges"></figure>

The waiting values always rise, so the ones to end are the newest. That makes the list a stack. Because its values keep one order, it is called a monotonic stack.

### Why nothing is missed

Take any window, and call its smallest value `v`. If `v` appears twice in it, take the last one. That value's widest window covers this whole window, so it is at least as long. We recorded `v` there, and the carry brought it down to this size. And every number we record or carry comes from a real window, so no answer is too large.

Three slips break this:

- **Skipping the carry.** On `arr = [2, 1, 3]`, no value has a widest window of size 2, so that size is never filled.
- **Stopping at an equal value on both sides.** On `arr = [5, 2, 5, 2, 5]`, each 2 would reach only 3 wide. Sizes 4 and 5 would get nothing. An equal value must stop the window on one side only.
- **Starting the best values at zero.** On `arr = [-3, -8, -1, -5]`, every answer is negative, so zero would win every size.

### Cost

Each value goes on the stack once and leaves at most once. Measuring the windows and carrying the answers are one pass each. So this is O(n) time. The stack, the stops and the best values take O(n) space.
