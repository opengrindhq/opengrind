def mct_from_leaf_values(arr: list[int]) -> int:
    n = len(arr)
    # largest[i][j]: the largest leaf at positions i through j.
    largest = [[0] * n for _ in range(n)]
    for i in range(n):
        top = 0
        for j in range(i, n):
            top = max(top, arr[j])
            largest[i][j] = top
    # best[i][j]: the cheapest tree over the same leaves. One leaf alone costs 0.
    best = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            cheapest = float("inf")
            for k in range(i, j):
                # The last join puts leaves i to k on the left and k + 1 to j on the right.
                before = best[i][k]
                after = best[k + 1][j]
                left = largest[i][k]
                right = largest[k + 1][j]
                join = left * right
                total = before + after + join
                cheapest = min(cheapest, total)
            best[i][j] = cheapest
    return best[0][n - 1]
