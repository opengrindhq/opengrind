def trap_rain_water(height_map: list[list[int]]) -> int:
    rows, cols = len(height_map), len(height_map[0])
    FAR = float("inf")  # above any height
    # Border cells sit at their own height. Interior cells start at FAR, above any possible level.
    level = [
        [height_map[r][c] if r in (0, rows - 1) or c in (0, cols - 1) else FAR for c in range(cols)]
        for r in range(rows)
    ]
    changed = True
    while changed:
        changed = False
        for r in range(1, rows - 1):
            for c in range(1, cols - 1):
                lowest_wall = min(level[r - 1][c], level[r + 1][c], level[r][c - 1], level[r][c + 1])
                new_level = max(height_map[r][c], lowest_wall)
                if new_level < level[r][c]:
                    level[r][c] = new_level
                    changed = True
    return sum(level[r][c] - height_map[r][c] for r in range(rows) for c in range(cols))
