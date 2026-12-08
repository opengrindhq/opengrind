## Rescan until nothing changes

From each node, add up the values after it. The first time the sum hits zero, cut that run out. Then start the scan again from the front, and stop only after a full scan finds nothing to cut. Every cut is correct, because the run removed adds up to zero. But a cut can create a new zero-sum run that starts earlier in the list, which is why the scan repeats. With `n` nodes there are up to about `n` passes of O(n^2) work: O(n^3) time, O(1) space.

## Running sums, keeping the last node for each sum

Walk the list keeping a running sum. If two positions have the same running sum, the nodes between them add up to zero, so they can all go. Pick the last position for each sum: that removes every zero-sum stretch, including stretches nested inside longer ones.

Take `[3, 2, -2, -1, 6, -6]`. The running sum is 0 at the dummy node in front, then 3, 5, 3, 2, 8, 2 after each real node. The sum 0 appears only at the dummy, so no run starts at the head. The sum 3 appears after the 3 and again after the -2, so the 2 and -2 between them go. The sum 2 appears after the -1 and again after the last node (-6), so the 6 and -6 go. What is left is the 3 and -1. The second walk does the cutting: each node points at the node that follows the last place with its running sum.

The first walk stores one entry per node, and the second walk is one pass: O(n) time, O(n) space.
