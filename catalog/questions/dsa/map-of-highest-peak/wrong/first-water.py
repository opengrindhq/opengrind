def highest_peak(is_water: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: every land cell measures to the first water cell in reading order.
    m, n = len(is_water), len(is_water[0])
    fi, fj = next((i, j) for i in range(m) for j in range(n) if is_water[i][j] == 1)
    return [
        [0 if is_water[i][j] == 1 else abs(i - fi) + abs(j - fj) for j in range(n)]
        for i in range(m)
    ]
