def selling_wood(m: int, n: int, prices: list[list[int]]) -> int:
    best = [[0] * (n + 1) for _ in range(m + 1)]
    for h, w, price in prices:
        best[h][w] = price
    for h in range(1, m + 1):
        for w in range(1, n + 1):
            value = best[h][w]
            # Cutting across the height gives heights i and h - i, both smaller, so their values are ready.
            for i in range(1, h // 2 + 1):
                value = max(value, best[i][w] + best[h - i][w])
            # Cutting across the width does the same with widths j and w - j.
            for j in range(1, w // 2 + 1):
                value = max(value, best[h][j] + best[h][w - j])
            best[h][w] = value
    return best[m][n]
