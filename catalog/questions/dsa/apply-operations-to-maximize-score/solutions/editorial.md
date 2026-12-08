## Widen each element's block by scanning

Each block gives its winner, the element with the highest prime score (ties to the smallest index), one multiplication. If we know how many blocks each element wins, multiply in the largest values first, as many times as they have blocks, until the operations run out.

To count an element's blocks, look at its neighbours. Step left while the neighbour's score is lower, because an equal score on the left would win the block. Step right while the neighbour's score is no higher, because an equal score on the right loses to the element on the left. The element then wins one block for each possible start and each possible end inside those limits.

This is correct, but on a run of equal scores each element scans to the far end of the run. Time is O(n²) in the worst case, plus O(n log n) for the sort. Space is O(n).

## Find the winning ranges with monotonic stacks

A monotonic stack finds every element's nearest stopping point on each side in one pass. Scanning left to right, keep a stack of indices whose scores are not yet beaten; pop anything with a lower score, and the top left is the nearest element with a score at least as high. Scanning right to left pops scores that are lower or equal, so the top that remains is strictly higher.

Take the first example, `nums = [2, 6, 4]` with k = 2. The prime scores are 1, 2 and 1. The 6 has no stopper on the left that is at least as high, so its left boundary is the start of the array. Its right boundary is the end too, since nothing to its right is higher. It wins (1 - (-1)) × (3 - 1) = 4 blocks. The 2 and 4 each win one block. The largest value is 6, and two operations multiply by 6 twice: 36.

Time is O(n log n) for the sort and O(M log log M) for the prime scores, where M is the largest value. Space is O(n + M).
