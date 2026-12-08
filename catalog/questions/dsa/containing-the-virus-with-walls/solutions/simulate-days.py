def explore(grid, r, c, seen):
    rows, cols = len(grid), len(grid[0])
    cells, threatened, walls = [], set(), 0
    stack = [(r, c)]
    seen[r][c] = True
    while stack:
        y, x = stack.pop()
        cells.append((y, x))
        for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
            if 0 <= ny < rows and 0 <= nx < cols:
                if grid[ny][nx] == 0:
                    threatened.add((ny, nx))
                    walls += 1  # one wall per shared side
                elif grid[ny][nx] == 1 and not seen[ny][nx]:
                    seen[ny][nx] = True
                    stack.append((ny, nx))
    return cells, threatened, walls


def contain_virus(is_infected: list[list[int]]) -> int:
    grid = [row[:] for row in is_infected]
    rows, cols = len(grid), len(grid[0])
    total = 0
    while True:
        seen = [[False] * cols for _ in range(rows)]
        # Regions come out in reading order of their first cell.
        regions = []
        for r in range(rows):
            for c in range(cols):
                if grid[r][c] == 1 and not seen[r][c]:
                    regions.append(explore(grid, r, c, seen))
        best = -1
        for i, (_, threatened, _) in enumerate(regions):
            if threatened and (best < 0 or len(threatened) > len(regions[best][1])):
                best = i
        if best < 0:
            return total
        cells, _, walls = regions[best]
        total += walls
        for r, c in cells:
            grid[r][c] = 2  # walled in: it no longer spreads
        for i, (_, threatened, _) in enumerate(regions):
            if i != best:
                for r, c in threatened:
                    grid[r][c] = 1
