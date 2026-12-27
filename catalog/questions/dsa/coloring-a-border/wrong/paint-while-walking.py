from collections import deque


def color_border(grid: list[list[int]], row: int, col: int, color: int) -> list[list[int]]:
    # Wrong on purpose: paints each border square as soon as it is found, so later checks see the new color.
    m, n = len(grid), len(grid[0])
    start = grid[row][col]
    seen = {(row, col)}
    queue = deque([(row, col)])
    while queue:
        r, c = queue.popleft()
        sides = []  # the color above, below, left and right; 0 is off the grid
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            side = grid[nr][nc] if 0 <= nr < m and 0 <= nc < n else 0
            sides.append(side)
            if side == start and (nr, nc) not in seen:
                seen.add((nr, nc))
                queue.append((nr, nc))
        same = sides.count(start)
        if same < 4:
            grid[r][c] = color
    return grid
