def selling_wood(m: int, n: int, prices: list[list[int]]) -> int:
    # best[h][w]: the most money from a piece h tall and w wide. It starts as the price of selling it whole.
    best = [[0] * (n + 1) for _ in range(m + 1)]
    for tall, wide, amount in prices:
        best[tall][wide] = amount
    for h in range(1, m + 1):
        for w in range(1, n + 1):
            whole = best[h][w]
            value = whole
            # Cut across, after i units of height. Both pieces are shorter, so their values are ready.
            for i in range(1, h // 2 + 1):
                top, bottom = best[i][w], best[h - i][w]
                across = top + bottom
                value = max(value, across)
            # Cut down, after j units of width. Both pieces are narrower.
            for j in range(1, w // 2 + 1):
                left, right = best[h][j], best[h][w - j]
                down = left + right
                value = max(value, down)
            best[h][w] = value
    return best[m][n]
