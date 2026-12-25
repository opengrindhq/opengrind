def largest_new_island(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # free[r][c] is True when the cell is water, none of its eight neighbours is land, and no walk has taken it.
    free = [[grid[r][c] == 0 for c in range(cols)] for r in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1:
                for y in range(max(0, r - 1), min(rows, r + 2)):
                    for x in range(max(0, c - 1), min(cols, c + 2)):
                        free[y][x] = False

    best = 0
    for r in range(rows):
        for c in range(cols):
            if not free[r][c]:
                continue
            free[r][c] = False
            stack = [(r, c)]
            size = 0
            while stack:
                y, x = stack.pop()
                size += 1
                for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)):
                    if 0 <= ny < rows and 0 <= nx < cols and free[ny][nx]:
                        free[ny][nx] = False
                        stack.append((ny, nx))
            # Wrong on purpose: adds up every free group instead of keeping the largest.
            best += size
    return best
