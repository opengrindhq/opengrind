def trap_rain_water(height_map: list[list[int]]) -> int:
    # Wrong on purpose: each cell is limited only by the highest wall in each of its four straight lines.
    rows, cols = len(height_map), len(height_map[0])
    total = 0
    for r in range(rows):
        for c in range(cols):
            walls = [
                max(height_map[r][:c], default=-1),
                max(height_map[r][c + 1:], default=-1),
                max((height_map[i][c] for i in range(r)), default=-1),
                max((height_map[i][c] for i in range(r + 1, rows)), default=-1),
            ]
            if min(walls) < 0:
                continue
            total += max(0, min(walls) - height_map[r][c])
    return total
