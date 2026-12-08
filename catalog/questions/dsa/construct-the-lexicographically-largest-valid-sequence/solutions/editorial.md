## Fill left to right, largest number first, and undo on a dead end

The answer is a fixed-length sequence of 2n - 1 spots, and the rules say exactly where each number's two copies go. So build it from the left. At the first empty spot, try the numbers from largest to smallest. A number k fits if its spot is free and the spot k to the right is also free. Place it, then move on to the next empty spot.

Trying the largest number first matters. The first complete sequence found this way is the largest one, because at every spot the biggest possible value was chosen.

A choice can still lead to a dead end, where some empty spot has no number that fits. When that happens, undo the most recent placement, and try the next smaller number at that spot. This is backtracking. It is a search, so its worst case is large. But for n up to 20, the largest-first order reaches a full sequence after very little backtracking, so the search is fast.

For n = 4, placing 4 at positions 0 and 4, then 2 at positions 1 and 3, then 3 at positions 2 and 5, and finally 1 at position 6 gives `[4, 2, 3, 2, 4, 3, 1]`, with no undoing needed.

Time is at most factorial in n in the worst case, and the search stops at the first full sequence. Space is O(n) for the sequence and the recursion.
