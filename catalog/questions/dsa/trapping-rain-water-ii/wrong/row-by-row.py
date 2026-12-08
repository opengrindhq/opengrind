def trap_rain_water(height_map: list[list[int]]) -> int:
    # Wrong on purpose: each row is treated as a one-dimensional elevation map on its own.
    total = 0
    for row in height_map:
        n = len(row)
        left_max = [0] * n
        right_max = [0] * n
        best = 0
        for i in range(n):
            left_max[i] = best
            best = max(best, row[i])
        best = 0
        for i in range(n - 1, -1, -1):
            right_max[i] = best
            best = max(best, row[i])
        for i in range(n):
            total += max(0, min(left_max[i], right_max[i]) - row[i])
    return total
