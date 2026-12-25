import heapq


def minimum_cost(source, target, original, changed, cost):
    INF = float("inf")
    adj = [[] for _ in range(26)]
    for x, y, z in zip(original, changed, cost):
        adj[ord(x) - 97].append((ord(y) - 97, z))
    total = 0
    # Each position gets its own search, so the same letter is searched from again for every repeat.
    for p, (s, t) in enumerate(zip(source, target)):
        start, goal = ord(s) - 97, ord(t) - 97
        # dist[letter] is the cheapest way known to turn the start letter into that letter.
        dist = [INF] * 26
        dist[start] = 0
        heap = [(0, start)]
        while heap:
            d, u = heapq.heappop(heap)
            if d > dist[u]:
                continue
            for v, z in adj[u]:
                if d + z < dist[v]:
                    dist[v] = d + z
                    heapq.heappush(heap, (dist[v], v))
        price = dist[goal]
        if price == INF:
            return -1
        total += price
    return total
