## Try every starting value

Whether a run fits depends on just two of its numbers, the largest and the smallest. But they can be anywhere inside it, and they change as the run changes.

The simplest way is to try every start. Stretch the run to the right, one number at a time, and keep the largest and smallest so far. When they are more than `limit` apart, stop. Every longer run holds those two numbers too, so none of them can fit.

The picture below runs this on the fourth example, with a limit of 4. The tinted columns are the run each start ends with, red when it broke the limit. The grid has a cell for every run, and each step fills one row.

<figure data-figure="every-start"></figure>

It is correct, because a run is only skipped when a shorter one from the same start is already too wide. But when long runs fit, each start reads most of the list again. For 100,000 equal numbers that is about 5 billion reads: O(n²) time and O(1) space.

## Two monotonic deques over a moving window

Look at the grid the other way, one column at a time. For each end, we only want the longest run that fits.

**Adding a number never narrows a run.** Once a start is too wide for one end, it is too wide for every later end. So the left end only ever moves right.

Take in one number on the right. While the run is too wide, move the left end on by one. What remains is the longest run ending there. This is called a sliding window.

<figure data-figure="window"></figure>

One problem is left. When the largest number drops out at the left, which number is the largest now? Searching the run each time could cost as much as the brute force.

So keep the numbers that can still become the largest. Say a new number is at least as big as an earlier one. The new one stays in the run longer, so the earlier one is never needed as the largest again. Rule it out at once.

The numbers still waiting then go down in value, and the first is the largest. When it leaves, the next one is ready. The smallest works the same way, with the comparison turned round.

We add and remove at the back, and also remove at the front. A list open at both ends is a deque. One kept in falling or rising order is a monotonic deque. We need two, holding positions, so we can tell when a front has left.

In the picture below, the green numbers in each row are one deque. Watch the 2 arrive at the end. The run drops four numbers before it fits again, and the 7 and then the 5 take over as the largest.

<figure data-figure="fronts"></figure>

### Why nothing is missed

A number is ruled out only when it has left the run, or when a later number does its job. So the two fronts are always the true largest and smallest. The left end moves only when the run is too wide, so each end gets its longest run.

Shortcuts fail here. Comparing only neighbours gives 6 on `nums = [1, 2, 3, 4, 5, 6]` with a limit of 2, where the answer is 3. Small steps add up. Comparing only the two ends of the run gives 3 on `nums = [2, 1, 3]` with a limit of 1, where the answer is 2. The smallest number is in the middle.

### Cost

One new number may rule out many, and the left end may move many times. But each position enters each deque once and leaves it at most once, and the left end passes each position at most once. That is O(n) time in all. The deques can hold the whole run, so the space is O(n).
