## Scan every window

For each starting position, extend the window one value at a time. Keep the smallest value seen so far in that window; adding a value either keeps that minimum or replaces it with the new value. Each time the window reaches a new length, compare its minimum with the best minimum recorded for that length.

This checks every window once, so it is O(n^2) time and O(n) space. It's correct, but it does too much work when `N` is 10,000.

## Widest window for each value

For each value, find the widest window in which it is the smallest. Using a stack, scan left to right and pop values that are no smaller than the current one. The popped values get their right boundary, and the value left on top gives the left boundary. The width is the gap between the two boundaries, minus one.

Record the value as a candidate for that width. Then go from the longest length down to length 1, carrying each answer into the length just below it. Every window of length k+1 contains a window of length k whose minimum is at least as large, so the answer for k is never smaller than the answer for k+1.

On the example `arr = [8, 6, 3, 3]`, the widest windows are: 8 has width 1, 6 has width 2, the first 3 has width 3, and the second 3 has width 4. Recorded values: size 1 gets 8, size 2 gets 6, size 3 gets 3, size 4 gets 3. The carry step changes nothing here, so the answer is `[8, 6, 3, 3]`.

Each value is pushed and popped once, so the whole thing is O(n) time and O(n) space.
