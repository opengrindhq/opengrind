def min_final_length(values: list[int]) -> int:
    n = len(values)
    prefix = [0] * (n + 1)
    for i, v in enumerate(values):
        prefix[i + 1] = prefix[i] + v
    # can[i][j] is True when values[i..j] collapses into one number.
    can = [[False] * n for _ in range(n)]
    for i in range(n):
        can[i][i] = True
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            total = prefix[j + 1] - prefix[i]
            # The values are positive, so at most one cut gives equal sums. -1 means none does.
            cut = -1
            for k in range(i, j):
                left_sum = prefix[k + 1] - prefix[i]
                right_sum = total - left_sum
                if left_sum == right_sum:
                    cut = k
                    break
            if cut >= 0:
                can[i][j] = can[i][cut] and can[cut + 1][j]
    # best[e] is the fewest numbers left from the first e values.
    best = [0] + [float('inf')] * n
    for end in range(1, n + 1):
        for start in range(end):
            if can[start][end - 1]:
                pieces = best[start] + 1
                best[end] = min(best[end], pieces)
    return best[n]
