from collections import deque


def minimum_visited_cells(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    # Each row and column keeps pointers that skip past cells already reached, so every cell is found once.
    row_next = [list(range(n + 1)) for _ in range(m)]
    col_next = [list(range(m + 1)) for _ in range(n)]

    def find(nxt, x):
        root = x
        while nxt[root] != root:
            root = nxt[root]
        while nxt[x] != root:
            following = nxt[x]
            nxt[x] = root
            x = following
        return root

    def reach(i, j):
        row_next[i][j] = j + 1
        col_next[j][i] = i + 1

    reach(0, 0)
    queue = deque([(0, 0, 1)])
    while queue:
        i, j, cells = queue.popleft()
        if (i, j) == (m - 1, n - 1):
            return cells
        jump = grid[i][j]
        k = find(row_next[i], j + 1)
        while k <= min(n - 1, j + jump):
            reach(i, k)
            queue.append((i, k, cells + 1))
            k = find(row_next[i], k + 1)
        r = find(col_next[j], i + 1)
        while r <= min(m - 1, i + jump):
            reach(r, j)
            queue.append((r, j, cells + 1))
            r = find(col_next[j], r + 1)
    return -1
