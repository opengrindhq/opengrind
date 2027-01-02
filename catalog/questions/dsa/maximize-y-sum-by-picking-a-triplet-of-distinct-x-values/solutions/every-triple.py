def max_y_sum(x: list[int], y: list[int]) -> int:
    n = len(x)
    best = None  # no allowed triple seen yet
    for i in range(n - 2):
        for j in range(i + 1, n - 1):
            for k in range(j + 1, n):
                total = y[i] + y[j] + y[k]
                distinct = x[i] != x[j] and x[i] != x[k] and x[j] != x[k]
                if distinct and (best is None or total > best):
                    best = total
    return -1 if best is None else best
