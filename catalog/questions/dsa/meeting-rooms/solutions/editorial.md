## Compare every pair

A clash can hide between any two meetings, and the list comes in no particular order.

Two meetings clash when both are running at once. That stretch runs from the later of their two starts to the earlier of their two ends. If the later start comes before the earlier end, the stretch is real and they clash. If it comes at or after the earlier end, there is a gap, or one meeting ends exactly as the other begins. That is allowed, so they don't clash.

The simplest plan checks that rule for every pair of meetings. The picture below walks the first example in the order given. Watch the grid of pairs: every cell gets a check, and the clash only turns up in the last one.

<figure data-figure="every-pair"></figure>

It is correct, since every pair is looked at. But n meetings make n(n − 1) / 2 pairs. For 10,000 meetings that is about 50 million checks. The time is O(n^2), and the space is O(1): only the two meetings and their two times are kept.

## Sort by start, then check neighbours

Put the meetings in order of their start times. Then a meeting can only clash with an earlier one if it clashes with the one just before it. So walk the sorted list once, and check each meeting against its neighbour on the left. If it starts before that meeting ends, the answer is `false`. If the walk ends with no clash, it is `true`.

The picture below walks the same example. Watch the grid again: each step checks one cell, and the other cells of its column turn grey without a check.

<figure data-figure="sort-then-scan"></figure>

The walk checks three pairs and stops at the clash. It never looks at the last meeting, which starts after every other one.

### Why neighbours are enough

Say the walk has reached a meeting and found no clash so far. Then every meeting ended by the time the next one began. So each meeting before the left neighbour had ended by the time the neighbour began, which is no later than this meeting's start. The left neighbour is the only earlier meeting that can still be running.

So if this meeting clashes with any earlier one, it clashes with its left neighbour, and the check catches it. If it doesn't, every meeting up to it has ended before it starts, and every later meeting starts later still. Those meetings can't clash with anything to come.

### Two easy slips

Check neighbours in start order, not in the order given. The list `[[0, 10], [11, 12], [1, 2]]` has a clash between its first and last meetings, which are not next to each other. Checking only the given neighbours answers `true`. The test `neighbour-trap` catches this.

Use a strict `<`. With `<=`, the meetings `[0, 5]` and `[5, 10]` count as a clash, but one ends exactly as the other begins, so the answer is `true`. The test `touch-trap` catches this.

### Cost

The sort takes O(n log n) time, and the walk O(n), so the time is O(n log n). The sorted copy takes O(n) space. Sorting the input in place would leave only the sort's own working memory.
