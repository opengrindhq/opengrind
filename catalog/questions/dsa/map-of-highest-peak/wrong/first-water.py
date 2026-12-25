def highest_peak(is_water: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: every land cell measures to the first water cell in reading order.
    m, n = len(is_water), len(is_water[0])
    water = [(r, c) for r in range(m) for c in range(n) if is_water[r][c] == 1]
    land = [(r, c) for r in range(m) for c in range(n) if is_water[r][c] == 0]
    fr, fc = water[0]
    height = [[0 if cell == 1 else -1 for cell in row] for row in is_water]
    for r, c in land:
        steps = abs(r - fr) + abs(c - fc)
        height[r][c] = steps
    return height
