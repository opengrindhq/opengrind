from collections import deque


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
    # Wrong on purpose: only a day that leaves two or more islands counts; leaving zero islands is ignored.
    if count_islands(grid) != 1:
        return 0
    for r in range(len(grid)):
        for c in range(len(grid[0])):
            if grid[r][c] == 1:
                flipped = [row[:] for row in grid]
                flipped[r][c] = 0
                if count_islands(flipped) >= 2:
                    return 1
    return 2
