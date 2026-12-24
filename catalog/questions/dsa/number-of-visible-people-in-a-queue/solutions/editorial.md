## Scan to the right for each person

One tall person can hide many others, or nobody at all. From one height alone, we can't tell how far somebody sees.

The simplest way is to check every pair. From person `i`, walk right one person at a time. Keep the tallest height passed so far. Person `j` is visible when the shorter of the two is taller than that.

The picture below does this on the fourth example. The grid has a cell for every pair, and each step fills one. Watch for the red cells: somebody in between blocks those.

<figure data-figure="scan-each-pair"></figure>

This is correct, because it applies the rule to every pair. But 100,000 people make about 5 billion pairs. That is O(n²) time, which is too slow. Apart from the answers it keeps a few numbers, so it is O(1) extra space.

Look at persons 2 and 3 in the picture. Person 1 is taller than both and stands in front of them. So person 0 had no reason to look at either.

## Monotonic stack from the right

Go through the line from the right end instead. Then everyone a new person could see has already been passed. We only need to remember the ones worth looking at.

Who can we forget? **Once a taller person stands in front of somebody, nobody further left can see them.** So a new person hides everyone shorter to their right, for good.

The people we keep therefore get taller as we look right, away from the new person. The nearest one is the shortest. We add and remove only at that near end, so they form a stack. Because its heights stay in order, it is called a monotonic stack.

Each new person does this:

1. While the person on top is shorter, count them and take them off.
2. If somebody is left on top, they are taller. Count them too, and stop.
3. Write down the count and go on the stack.

In the picture below, watch person 1. They take two people off, then also see the taller one left on top.

<figure data-figure="people-in-view"></figure>

### Why the count is right

Everyone taken off is visible. The people standing in front of them are all shorter than they are, or they would have come off earlier. The first taller person is visible for the same reason. They block the view of everyone after them, so stopping there misses nobody.

The last picture runs the same code beside the grid of pairs. Every look finds a person to count. Every pair we skip has a cross, because somebody in between blocks it.

<figure data-figure="skipped-pairs"></figure>

Two slips break this:

- **Counting only the people taken off.** On `[10, 6, 8]`, the person of height 6 takes nobody off and gets 0. They see the 8, so the answer is 1.
- **Going on the stack before counting.** Then the new person is on top and counts themselves. On `[8]` that gives 1, but nobody is there to see.

### Cost

One person may take many others off, so the loop inside a loop looks slow. But each person goes on the stack once and comes off at most once. Each person also counts at most one taller person. So the whole run is O(n) time.

If heights rise from left to right, nobody ever comes off, so the stack takes O(n) space.
