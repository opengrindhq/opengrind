from collections import deque
from itertools import combinations


def count_islands(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    seen = [[False] * cols for _ in range(rows)]
    islands = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1 and not seen[r][c]:
                islands += 1
                seen[r][c] = True
                queue = deque([(r, c)])
                while queue:
                    y, x = queue.popleft()
                    for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)):
                        if 0 <= ny < rows and 0 <= nx < cols and grid[ny][nx] == 1 and not seen[ny][nx]:
                            seen[ny][nx] = True
                            queue.append((ny, nx))
    return islands


def min_days(grid: list[list[int]]) -> int:
    land = [(r, c) for r in range(len(grid)) for c in range(len(grid[0])) if grid[r][c] == 1]
    for days in range(len(land) + 1):
        for picked in combinations(land, days):
            flipped = [row[:] for row in grid]
            for r, c in picked:
                flipped[r][c] = 0
            if count_islands(flipped) != 1:
                return days
    return len(land)
