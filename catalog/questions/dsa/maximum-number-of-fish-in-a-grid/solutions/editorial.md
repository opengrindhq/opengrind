## Breadth-first search per water component

The rules allow moving between adjacent water cells without restriction, and entering an already-cleared water cell is always permitted. This means starting at any cell in a connected group of water cells allows the fisher to catch every fish in that entire component. The problem reduces to finding the connected component of water cells with the largest total sum of fish.

Iterate through every cell in the grid. Whenever an unvisited cell with `grid[r][c] > 0` is found, run breadth-first search using a queue. Mark cells as visited upon enqueuing, sum their fish, and update the maximum total seen. This takes O(m × n) time and O(m × n) space.

## Depth-first search with visited tracking

Instead of an explicit queue, depth-first search traverses each connected component recursively. For each unvisited water cell `(r, c)`, mark it visited and sum its fish along with the recursive results from its 4-directional neighbors. Keep the maximum over all starting cells.

Walkthrough on Example 1:
- At `(0, 1)`, we encounter 5 fish. DFS visits adjacent water cells `(1, 1)` (4 fish) and `(1, 0)` (3 fish). The component sum is `5 + 4 + 3 = 12`.
- At `(1, 3)`, DFS visits `(1, 3)` (2 fish), `(2, 3)` (6 fish), and `(3, 3)` (1 fish). The component sum is `2 + 6 + 1 = 9`.
- All other cells are 0 (land) or already visited.

The maximum fish collected is `max(12, 9) = 12`.

Every cell is visited a constant number of times: O(m × n) time and O(m × n) space for the recursion stack and visited array.
