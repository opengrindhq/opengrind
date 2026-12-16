## Scan the list

Start with the simplest search that is always right. Look at each value in turn, and return the index of the first one that equals the target. Any rotation works, because the scan never uses the order of the list.

The picture below walks `[5, 6, 1, 2, 3, 4]` looking for 2. It looks at four values, one position at a time, and stops at index 3.

<figure data-figure="scan"></figure>

At 5,000 values this scan is fast enough to pass every test. But the statement asks for O(log n) time, and a scan takes time that grows with the length. So it answers the question without meeting its requirement. Time is O(n) and space is O(1).

## Find the ordered side, then keep the side that holds the target

The scan throws away the order the list still has. Use it. Take the middle value. If it is the target, you are done.

Otherwise one side of the middle is still in increasing order. Check the left end against the middle. If the left end is at most the middle, the left side is in order. If not, the right side is.

Test whether the target lies inside the ordered side, between its two ends. If it does, keep that side, because the target can only be there. If it does not, the target must be on the other side, so keep that one. Each pass halves the window, so the time is O(log n).

The picture below walks the same list. The bracket is the window still in play, and the pointers mark its two ends and its middle. The first pass finds the right side in order, and keeps it. The second finds the left side in order, and keeps that. On the third pass the middle holds the 2.

<figure data-figure="split"></figure>

Include the left end of the ordered side in the range test. A target equal to that end belongs in the ordered side, and leaving it out sends the search the wrong way.

Each pass does a constant amount of work and keeps at most half the window, so the passes stop after about log n of them. Time is O(log n), and space is O(1), since only three positions are stored.
