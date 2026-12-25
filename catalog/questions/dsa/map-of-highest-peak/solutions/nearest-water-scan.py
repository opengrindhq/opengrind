def highest_peak(is_water: list[list[int]]) -> list[list[int]]:
    m, n = len(is_water), len(is_water[0])
    water = [(r, c) for r in range(m) for c in range(n) if is_water[r][c] == 1]
    land = [(r, c) for r in range(m) for c in range(n) if is_water[r][c] == 0]
    height = [[0 if cell == 1 else -1 for cell in row] for row in is_water]
    for r, c in land:
        limits = [abs(r - wr) + abs(c - wc) for wr, wc in water]
        height[r][c] = min(limits)  # every limit must hold, so the lowest decides
    return height
