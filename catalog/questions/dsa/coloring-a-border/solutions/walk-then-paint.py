from collections import deque


def color_border(grid: list[list[int]], row: int, col: int, color: int) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    start = grid[row][col]
    seen = {(row, col)}
    queue = deque([(row, col)])
    border = []
    while queue:
        r, c = queue.popleft()
        on_border = False
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if not (0 <= nr < m and 0 <= nc < n) or grid[nr][nc] != start:
                on_border = True
            elif (nr, nc) not in seen:
                seen.add((nr, nc))
                queue.append((nr, nc))
        if on_border:
            border.append((r, c))
    # Paint only after the walk, so every check above saw the original colors.
    for r, c in border:
        grid[r][c] = color
    return grid
