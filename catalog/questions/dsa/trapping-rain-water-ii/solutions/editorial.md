## Lower each water level until nothing changes

Start every interior cell at a level far above any real water surface, and every border cell at its own height, since water cannot stay on the edge. Then repeat: for each interior cell, its level becomes the higher of its own height and the lowest level among its four neighbours. Stop when a full pass changes nothing. Each cell holds its final level minus its height. This is correct, because levels only ever go down and never drop below the true answer. But one pass can move water only one cell, so for a grid of 200 by 200 cells it can take many passes: O((m * n)^2) in the worst case.

## Flood inward from the lowest border cell

Water can only leave through a border cell, so start with all border cells in a min-heap by height. Pop the lowest cell. Each of its unseen neighbours is then at most at that level, so it holds water up to that level if it is lower. Mark it seen, add its water to the total, and push it back with the higher of its own height and the popped level. Repeat until the heap is empty.

On `[[1, 1, 1], [1, 0, 1], [1, 1, 1]]`, the eight border cells all have height 1 and go on the heap. The first pop is a border 1, which reaches the centre 0. The centre holds `1 - 0 = 1` unit, and goes back on the heap at level 1. Every other neighbour is already seen, so the total is 1.

Each cell enters the heap once, and each heap operation costs O(log(m * n)). So the time is O(m * n * log(m * n)), and the space is O(m * n) for the seen marks and the heap.
