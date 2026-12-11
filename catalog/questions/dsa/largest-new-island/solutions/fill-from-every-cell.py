def largest_new_island(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])

    def usable(r, c):
        if grid[r][c] == 1:
            return False
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                y, x = r + dr, c + dc
                if 0 <= y < rows and 0 <= x < cols and grid[y][x] == 1:
                    return False
        return True

    best = 0
    for r in range(rows):
        for c in range(cols):
            if not usable(r, c):
                continue
            # A fresh walk from every cell, with no memory shared between walks.
            seen = {(r, c)}
            stack = [(r, c)]
            while stack:
                y, x = stack.pop()
                for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)):
                    if 0 <= ny < rows and 0 <= nx < cols and (ny, nx) not in seen and usable(ny, nx):
                        seen.add((ny, nx))
                        stack.append((ny, nx))
            best = max(best, len(seen))
    return best
