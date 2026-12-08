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
            for k in range(i, j):
                left_sum = prefix[k + 1] - prefix[i]
                right_sum = prefix[j + 1] - prefix[k + 1]
                if can[i][k] and can[k + 1][j] and left_sum == right_sum:
                    can[i][j] = True
                    break
    # best[e] is the fewest numbers left from the first e values.
    best = [0] + [float('inf')] * n
    for end in range(1, n + 1):
        for start in range(end):
            if can[start][end - 1] and best[start] + 1 < best[end]:
                best[end] = best[start] + 1
    return best[n]
