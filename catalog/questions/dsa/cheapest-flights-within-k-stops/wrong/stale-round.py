def find_cheapest_price(n, flights, src, dst, k):
    # Wrong on purpose: each round updates the costs in place, so one round can chain two flights.
    INF = float("inf")
    cost = [INF] * n
    cost[src] = 0
    for _ in range(k + 1):
        for a, b, price in flights:
            if cost[a] + price < cost[b]:
                cost[b] = cost[a] + price
    return cost[dst] if cost[dst] < INF else -1
