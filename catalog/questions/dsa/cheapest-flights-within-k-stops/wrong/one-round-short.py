def find_cheapest_price(n, flights, src, dst, k):
    # Wrong on purpose: k rounds allow only k flights, one fewer than k stops allow.
    INF = float("inf")
    cost = [INF] * n
    cost[src] = 0
    for _ in range(k):
        before = cost[:]
        for a, b, price in flights:
            if before[a] + price < cost[b]:
                cost[b] = before[a] + price
    return cost[dst] if cost[dst] < INF else -1
