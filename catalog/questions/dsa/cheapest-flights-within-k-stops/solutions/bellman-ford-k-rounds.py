def find_cheapest_price(n, flights, src, dst, k):
    INF = float("inf")
    cost = [INF] * n
    cost[src] = 0
    # After round j, cost[c] is the cheapest trip to c using at most j flights.
    for _ in range(k + 1):
        before = cost[:]
        for a, b, price in flights:
            total = before[a] + price
            if total < cost[b]:
                cost[b] = total
    return cost[dst] if cost[dst] < INF else -1
