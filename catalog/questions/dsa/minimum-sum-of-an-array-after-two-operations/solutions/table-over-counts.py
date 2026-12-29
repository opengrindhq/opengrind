def min_array_sum(nums: list[int], k: int, op1: int, op2: int) -> int:
    INF = float("inf")
    # best[a][b]: the smallest sum so far after a halvings and b subtractions have been used.
    best = [[INF] * (op2 + 1) for _ in range(op1 + 1)]
    best[0][0] = 0
    for idx, x in enumerate(nums):
        half = (x + 1) // 2
        # Each option: (halvings used, subtractions used, the value left at this position).
        options = [(0, 0, x), (1, 0, half)]
        both = []
        if x >= k:
            lower = x - k
            options.append((0, 1, lower))
            both.append((lower + 1) // 2)
        if half >= k:
            both.append(half - k)
        if both:
            options.append((1, 1, min(both)))

        next_best = [[INF] * (op2 + 1) for _ in range(op1 + 1)]
        # After idx values, at most idx halvings and idx subtractions have been used.
        for a in range(min(op1, idx) + 1):
            for b in range(min(op2, idx) + 1):
                cur = best[a][b]
                if cur == INF:
                    continue
                for halvings, subtractions, value in options:
                    na, nb = a + halvings, b + subtractions
                    if na <= op1 and nb <= op2:
                        total = cur + value
                        old = next_best[na][nb]
                        next_best[na][nb] = min(old, total)
        best = next_best
    return int(min(min(row) for row in best))
