def min_array_sum(nums: list[int], k: int, op1: int, op2: int) -> int:
    INF = float("inf")
    # best[a][b]: the smallest sum so far after a halvings and b subtractions have been used.
    best = [[INF] * (op2 + 1) for _ in range(op1 + 1)]
    best[0][0] = 0
    for idx, x in enumerate(nums):
        half = (x + 1) // 2
        # Each option: (halvings used, subtractions used, the value left at this position).
        options = [(0, 0, x), (1, 0, half)]
        if x >= k:
            options.append((0, 1, x - k))
        both = []
        if x >= k:
            both.append((x - k + 1) // 2)
        if half >= k:
            both.append(half - k)
        if both:
            options.append((1, 1, min(both)))
        new = [[INF] * (op2 + 1) for _ in range(op1 + 1)]
        # After idx values, at most idx halvings and idx subtractions have been used.
        for a in range(min(op1, idx) + 1):
            for b in range(min(op2, idx) + 1):
                cur = best[a][b]
                if cur == INF:
                    continue
                for da, db, value in options:
                    na, nb = a + da, b + db
                    if na <= op1 and nb <= op2 and cur + value < new[na][nb]:
                        new[na][nb] = cur + value
        best = new
    return int(min(min(row) for row in best))
