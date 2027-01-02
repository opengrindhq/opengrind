## Grow every path, one jump at a time

The number in a cell fixes how far a jump goes, but not which way. So a path can split at every cell, and some of its branches run into dead ends or back into themselves. Nothing at a corner tells us which ones reach the center.

The simplest way is to keep a list of every path so far. It begins with four paths, one on each corner. Each round looks at the last cell of every path:

- On the center, the path is counted and ends.
- Anywhere else, we make one longer copy for each jump that stays in the grid and lands on a cell this path has not used.

Repeat until the list is empty. The picture below runs this on the fourth example.

<figure data-figure="all-paths"></figure>

This is correct, because each path makes its own copy for each jump. But the list holds all the paths of one length at once, and every copy repeats the whole path before it. On a 5 × 5 grid of ones, the list grows to 24,184 paths.

A path has at most N² cells, and each cell allows at most four jumps. That gives O(N² × 4^(N²)) time, and the list can need as much space.

## Walk from each corner

We only need the number of paths, so there is no reason to hold them all. One path at a time is enough.

Start on a corner and take the first jump that works. Keep going until the path reaches the center or has no jump left. Then step back one cell and try that cell's next jump. Following one path as deep as it goes before trying another is called depth-first search.

Now one grid of marks can serve every path. Mark a cell when the path lands on it. Clear the mark when the path steps back from it. So a mark means "on this path now", and never "seen before". Undoing a choice on the way back is called backtracking.

Each call returns the number of paths found from its cell. The center returns 1. Any other cell returns the sum of what its jumps return, and a dead end returns 0.

The picture below walks the same grid. Watch the cells at the left, (0, 0) and (1, 0). Both corners' paths need them, and the second can use them only because the first set them free.

<figure data-figure="mark-and-free"></figure>

A 0 needs no check of its own. A jump of 0 lands on the same cell, which is marked, so it is refused.

### Why the marks must be cleared

The picture below runs the same search without the line that clears a mark. The first corner still finds its path. The second corner finds (0, 0) marked, and its path is lost.

<figure data-figure="never-freed"></figure>

On the first example this mistake returns 4, and the answer is 32.

### Why the count is right

Two different paths part at some cell, where each takes a different jump. The search tries each jump from a cell once, so it meets every path once. It refuses a jump only when it leaves the grid or lands on a cell the path is using, and no valid path makes such a jump.

### Cost

The time is O(4^(N²)) at worst: at most N² cells on a path, and at most four jumps from each. Real runs are far smaller, because paths hit the edge and their own cells. On a 5 × 5 grid of ones the search lands on a cell 161,188 times.

Space is O(N²). The marks take one value per cell, and the calls go at most N² deep.
