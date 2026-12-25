def minimum_cost(source, target, original, changed, cost):
    INF = float("inf")
    edges = [(ord(x) - 97, ord(y) - 97, z) for x, y, z in zip(original, changed, cost)]
    # table[i][j] is the cheapest way to turn letter i into letter j, one row for each starting letter.
    table = []
    for start in range(26):
        dist = [INF] * 26
        dist[start] = 0
        # Go over every change until nothing gets cheaper. A cheapest chain has at most 25 changes.
        for _ in range(26):
            moved = False
            for a, b, z in edges:
                if dist[a] + z < dist[b]:
                    dist[b] = dist[a] + z
                    moved = True
            if not moved:
                break
        table.append(dist)
    total = 0
    for s, t in zip(source, target):
        price = table[ord(s) - 97][ord(t) - 97]
        if price == INF:
            return -1
        total += price
    return total
