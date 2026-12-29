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

    row_next[0][0] = col_next[0][0] = 1
    queue = deque([(0, 0, 1)])
    while queue:
        i, j, cells = queue.popleft()
        if (i, j) == (m - 1, n - 1):
            return cells
        jump = grid[i][j]
        far_right = min(n - 1, j + jump)
        k = first_right = find(row_next[i], j + 1)
        while k <= far_right:
            row_next[i][k], col_next[k][i] = k + 1, i + 1
            queue.append((i, k, cells + 1))
            k = find(row_next[i], k + 1)
        far_down = min(m - 1, i + jump)
        r = first_down = find(col_next[j], i + 1)
        while r <= far_down:
            row_next[r][j], col_next[j][r] = j + 1, r + 1
            queue.append((r, j, cells + 1))
            r = find(col_next[j], r + 1)
    return -1
