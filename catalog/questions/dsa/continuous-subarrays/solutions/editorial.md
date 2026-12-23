## Check every run

Whether a run counts depends on just two of its values, the largest and the smallest. But they can be anywhere inside it, and they change as the run changes.

The simplest way is to try every start. Stretch the run to the right, one value at a time, and keep the largest and smallest so far. When they are more than 2 apart, stop. Every longer run from that start holds those two values too, so none of them can count.

The picture below runs this on the fourth example. The grid has a cell for every run, and each step fills one row. The answer is the number of green cells.

<figure data-figure="every-start"></figure>

It is correct, because a run is only skipped when a shorter one inside it is already too wide. But it counts runs one by one, and there can be about 5 billion of them for 100,000 equal values. That is O(n²) time and O(1) space.

## Sliding window with two deques

Look at the grid the other way, one column at a time. A column holds every run that ends at one value.

**Leaving values out never widens a run.** So once a start fits, every later start in that column fits too. The runs that count form one block, and its size is a subtraction, not a search.

It also works the other way round: adding values never narrows a run. A start that is too wide now is too wide for every later end. So the left edge of the block only ever moves right.

Take in one value on the right. While the window is too wide, move its left edge on by one. Then add the window's length to the total. This is called a sliding window.

<figure data-figure="window"></figure>

The same cells turn green as before, but each step now counts a whole block at once.

One problem is left. When the largest value drops out at the left, which value is the largest now? Searching the window each time could cost as much as the brute force.

So keep only the values that can still become the largest. Say a new value is at least as big as an earlier one. The new one stays in the window longer, so the earlier one is never needed as the largest again. Rule it out at once.

The values still waiting go down in size, and the first is the largest. When it leaves, the next one is ready. The smallest works the same way, with the comparison turned round.

We add and remove at the back, and also remove at the front. A list open at both ends is a deque. One kept in falling or rising order is a monotonic deque. We need two, holding positions, so we can tell when a front has left.

In the picture below, the green values in each row are one deque. Watch the 5 arrive. Dropping the 7 doesn't help, so the 8 has to go too, and the 6 takes over as the largest.

<figure data-figure="fronts"></figure>

### Why nothing is missed

A value is ruled out only when it has left the window, or when a later value does its job. So the two fronts are always the true largest and smallest. The left edge moves only when the window is too wide, so it stops at the first start that fits. Each run is counted once, at its last value.

Shortcuts fail here. Comparing a new value only with the first one in the window gives 6 on `nums = [3, 1, 5]`, where the answer is 4. The 1 in the middle is too far from the 5. Restarting at the new value when the window breaks gives 7 on `nums = [1, 2, 3, 4]`, where the answer is 9. It forgets the shorter runs that still end there.

### Cost

One new value may rule out several, and the left edge may move several times. But each position enters each deque once and leaves it at most once, and the left edge passes each position at most once. That is O(n) time in all.

The space is O(n). The JavaScript lists keep the positions their fronts have passed, so they can grow with the input. True deques stay tiny here: their values are all different and close together, so each holds at most four. If the values could differ by any amount `k`, a deque could hold the whole window.
