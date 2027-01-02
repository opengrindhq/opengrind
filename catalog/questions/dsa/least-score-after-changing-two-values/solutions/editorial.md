## Try every two to change

A new value can be any whole number, so there seem to be endless choices. Most of them don't matter.

Pick the two entries to change, and look at the ones we keep. There is always at least one. Set both new values to a copy of a kept value, as in the picture below.

<figure data-figure="copy-kept"></figure>

Two equal values have a gap of 0, so the low score is 0. It can't be lower. The copies add no new highest or lowest value, so the high score is the highest kept value minus the lowest. We call that the spread of the kept values. No new values can make the high score smaller, because the kept values are still in the list.

So the score is just the spread of the kept values. The only real choice is which two to change. The simplest way is to try every pair and measure what's left.

<figure data-figure="every-two"></figure>

The picture above runs this on five values. It is correct, because no pair is skipped. But there are about n²/2 pairs, and each one scans the list. That is O(n³) time and O(1) space, hopeless for 100,000 values.

## Sort and compare three blocks

Which pairs can we skip? The spread depends only on the lowest and highest values we keep. Changing any value between them leaves the spread as it was.

Sorting puts those two at the ends. In the picture below, watch the bracket: it gets shorter only when an end goes.

<figure data-figure="inner-value"></figure>

So both changes can go to the ends. Two changes split between two ends in only three ways: both at the top, one at each end, or both at the bottom. In each case the kept values are n − 2 neighbours in sorted order, one unbroken block.

The picture below measures the three blocks. Each one starts one place further right than the one before.

<figure data-figure="three-blocks"></figure>

### Why nothing is missed

Take any n − 2 values to keep, and call the smallest one `a`. In sorted order, the block that starts at `a` holds the n − 2 closest values from there up. So its highest value is no higher than the highest in our choice, and its spread is no larger. Some block is always at least as good, and we measure every block.

### Two ways to go wrong

**Skipping the middle block.** It is tempting to change only the two largest or the two smallest. On the values above, those give 17 and 40. The answer, 6, needs one change at each end.

**Choosing one change at a time.** Another idea is to change whichever end has the wider gap to its neighbour, twice. On `[3, 9, 12, 15, 30, 31]` it starts with the 3, because 31 is only 1 above 30. It ends with a score of 19. Changing 30 and 31 together gives 12.

### Cost

Sorting takes O(n log n) time. The three measurements take constant time, so the total is O(n log n). The sorted copy takes O(n) space.
