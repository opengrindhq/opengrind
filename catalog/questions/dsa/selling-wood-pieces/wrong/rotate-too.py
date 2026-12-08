def selling_wood(m: int, n: int, prices: list[list[int]]) -> int:
    best = [[0] * (n + 1) for _ in range(m + 1)]
    # Wrong on purpose: the price of a shape is also given to its turned shape, which the grain forbids.
    for h, w, price in prices:
        best[h][w] = price
        if w <= m and h <= n:
            best[w][h] = max(best[w][h], price)
    for h in range(1, m + 1):
        for w in range(1, n + 1):
            value = best[h][w]
            for i in range(1, h // 2 + 1):
                value = max(value, best[i][w] + best[h - i][w])
            for j in range(1, w // 2 + 1):
                value = max(value, best[h][j] + best[h][w - j])
            best[h][w] = value
    return best[m][n]
