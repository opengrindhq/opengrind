def min_cost(price: list[list[int]]) -> int:
    n = len(price)
    best = [0] * n
    for j in range(1, n):
        best[j] = min(best[i] + price[i][j] for i in range(j))
    return best[n - 1]
