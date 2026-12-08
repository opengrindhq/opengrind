## Search arrangements level by level

Treat each arrangement of the six cells as one state. From the start, every slide of the empty cell gives a new state one step further away. A breadth-first search visits all states one step away before any state two steps away, and it remembers which states it has already seen so none is queued twice.

The first time the solved layout is reached, the step count is the fewest possible. If the queue empties without reaching it, no sequence of slides solves the puzzle, and the answer is -1.

There are only 6! = 720 arrangements of six distinct cells, and each has at most four slides. So the search is bounded by a fixed size, and the time and space are both O(1) for this board. Only half of the 720 arrangements can ever be solved; the others are the ones with the wrong parity of swaps.

Walk through example 2, `board = [[1, 2, 0], [4, 5, 3]]`. The start state is `1 2 0 4 5 3`, at step 0. The empty cell is in the top right corner. It has two neighbours: the 2 to its left and the 3 below it. Sliding the 3 up gives `1 2 3 4 5 0`, which is the solved layout, at step 1. The search stops there and returns 1.
