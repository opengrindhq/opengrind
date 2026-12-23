def find_cheapest_price(n, flights, src, dst, k):
    graph = [[] for _ in range(n)]
    for a, b, price in flights:
        graph[a].append((b, price))

    max_flights = k + 1  # k stops on the way, then the flight that lands at dst
    on_path = [False] * n
    on_path[src] = True
    best = None

    def walk(node, cost, used):
        nonlocal best
        if node == dst:
            if best is None or cost < best:
                best = cost
            return
        if used == max_flights:
            return
        for nxt, price in graph[node]:
            if not on_path[nxt]:
                on_path[nxt] = True
                walk(nxt, cost + price, used + 1)
                on_path[nxt] = False

    walk(src, 0, 0)
    return -1 if best is None else best
