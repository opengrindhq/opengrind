## Check every position

A match can sit anywhere in the list, and there may be several. We want the smallest.

The simplest way is to walk from left to right and compare each value with its position. The first match is the smallest one, so we can stop there. The picture below walks `arr = [-5, -3, 2, 3, 4, 7, 9]`.

<figure data-figure="scan"></figure>

If the walk reaches the end with no match, the answer is `-1`.

This is correct, because no position is skipped. It takes O(n) time, since a list with no match is read to the end. It uses O(1) space. But it never uses the order of the list.

## Search for the first value that is not below its position

Take each value minus its position, and call that the gap. A match is a gap of 0.

Move one step right. The position grows by exactly 1. The values are different integers in increasing order, so the value grows by at least 1. So the gap can rise or stay level, but it never falls.

<figure data-figure="gaps"></figure>

That splits the list into two blocks: negative gaps first, then gaps of 0 or more. No match is in the first block. The second block starts with its smallest gap, so if any gap is 0, the first one is.

So we look for the start of the second block. Look at the gap in the middle:

- If it is negative, every gap to its left is negative too. Drop the middle and everything before it.
- Otherwise the block has already started. Drop everything after the middle, but keep the middle, which may be the start.

Each look drops about half of the positions left. This is binary search. Watch the first step below: position 3 is a match, and the search still goes on, because a smaller one may match too.

<figure data-figure="halve"></figure>

### The last check

The search finds where the second block starts. It doesn't promise a gap of 0 there, because the gap can start above 0 or jump over it. The picture below runs the same search on `arr = [2, 3, 5, 9, 12]`.

<figure data-figure="no-match"></figure>

So compare the value with the position once more, and return `-1` if they differ.

There may also be no second block at all. On `arr = [-1]`, the only gap is negative. That is why `hi` starts just past the last position. Then `lo` ends at the list's length, 1, and we must check for that before reading `arr[lo]`.

### Two traps

Returning the middle position as soon as it matches can miss a smaller match. On `arr = [0, 1, 2, 3, 4, 5, 9]`, the middle position 3 matches, but the answer is 0.

Leaving out the last check returns a position that doesn't match. On `arr = [5, 6, 7]`, the search ends at position 0, which holds 5. The answer is `-1`.

### Cost

Each step halves the positions left, so the search takes O(log n) time. A list of 9,999 values needs at most 14 looks. Only a few variables are kept, so it uses O(1) space.
