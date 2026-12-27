STEPS = ((1, 0), (-1, 0), (0, 1), (0, -1))


def explore(grid, start, seen):
    rows, cols = len(grid), len(grid[0])
    cells, threatened, walls = [], set(), 0
    stack = [start]
    seen.add(start)
    while stack:
        y, x = stack.pop()
        cells.append((y, x))
        for ny, nx in [(y + dy, x + dx) for dy, dx in STEPS if 0 <= y + dy < rows and 0 <= x + dx < cols]:
            if grid[ny][nx] == 0:
                threatened.add((ny, nx))
                walls += 1  # one wall per shared side
            elif grid[ny][nx] == 1 and (ny, nx) not in seen:
                seen.add((ny, nx))
                stack.append((ny, nx))
    return cells, threatened, walls


def contain_virus(is_infected: list[list[int]]) -> int:
    grid = [row[:] for row in is_infected]
    total = 0
    while True:
        # Regions come out in reading order of their first cell.
        infected = [(r, c) for r, row in enumerate(grid) for c, value in enumerate(row) if value == 1]
        seen, regions = set(), []
        for start in infected:
            if start not in seen:
                regions.append(explore(grid, start, seen))
        best = -1
        for i, (_, threatened, _) in enumerate(regions):
            if threatened and (best < 0 or len(threatened) > len(regions[best][1])):
                best = i
        if best < 0:
            return total
        cells, _, needed = regions[best]
        total += needed
        for r, c in cells:
            grid[r][c] = 2  # walled in: it no longer spreads
        for i, (_, threatened, _) in enumerate(regions):
            if i != best:
                for r, c in threatened:
                    grid[r][c] = 1
