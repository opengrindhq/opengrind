def min_cost(n: int, a: int, b: int) -> int:
    cost = [0] * (n + 1)
    cost[1] = a
    for i in range(2, n + 1):
        cost[i] = cost[i - 1] + a
        if i % 2 == 0:
            cost[i] = min(cost[i], cost[i // 2] + b)
    return cost[n]
