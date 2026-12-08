def min_cost(n: int, cuts: list[int]) -> int:
    points = [0] + sorted(cuts) + [n]
    m = len(points)
    # cost[i][j]: least cost of making every cut strictly between points i and j
    cost = [[0] * m for _ in range(m)]
    for length in range(2, m):
        for i in range(m - length):
            j = i + length
            cheapest_inner = min(cost[i][k] + cost[k][j] for k in range(i + 1, j))
            cost[i][j] = cheapest_inner + points[j] - points[i]
    return cost[0][m - 1]
