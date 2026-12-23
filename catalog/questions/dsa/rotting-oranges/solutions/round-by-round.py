def oranges_rotting(grid):
    rows, cols = len(grid), len(grid[0])
    tray = [row[:] for row in grid]
    minutes = 0
    while True:
        # Collect first, so the oranges that rot this minute can't pass the rot on within it.
        rotting = []
        for r in range(rows):
            for c in range(cols):
                if tray[r][c] != 1:
                    continue
                for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
                    if 0 <= nr < rows and 0 <= nc < cols and tray[nr][nc] == 2:
                        rotting.append((r, c))
                        break
        if not rotting:
            break
        for r, c in rotting:
            tray[r][c] = 2
        minutes += 1
    if any(1 in row for row in tray):
        return -1
    return minutes
