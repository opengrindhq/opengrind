def highest_peak(is_water: list[list[int]]) -> list[list[int]]:
    m, n = len(is_water), len(is_water[0])
    water = [(i, j) for i in range(m) for j in range(n) if is_water[i][j] == 1]
    return [
        [0 if is_water[i][j] == 1 else min(abs(i - x) + abs(j - y) for x, y in water) for j in range(n)]
        for i in range(m)
    ]
