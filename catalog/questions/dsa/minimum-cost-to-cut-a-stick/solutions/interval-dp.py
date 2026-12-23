def min_cost(n: int, cuts: list[int]) -> int:
    points = [0] + sorted(cuts) + [n]
    m = len(points)
    # cost[i][j]: least cost of making every cut strictly between points i and j
    cost = [[0] * m for _ in range(m)]
    for gap in range(2, m):
        for i in range(m - gap):
            j = i + gap
            piece = points[j] - points[i]
            cheapest = float("inf")
            for k in range(i + 1, j):  # the cut made first in this piece
                left = cost[i][k]
                right = cost[k][j]
                total = piece + left + right
                if total < cheapest:
                    cheapest = total
            cost[i][j] = cheapest
    return cost[0][m - 1]
