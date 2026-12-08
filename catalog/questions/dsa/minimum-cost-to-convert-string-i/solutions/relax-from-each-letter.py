def minimum_cost(source, target, original, changed, cost):
    INF = float("inf")
    edges = [(ord(x) - 97, ord(y) - 97, z) for x, y, z in zip(original, changed, cost)]
    # For each starting letter, relax every change until nothing gets cheaper.
    table = []
    for s in range(26):
        dist = [INF] * 26
        dist[s] = 0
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
        d = table[ord(s) - 97][ord(t) - 97]
        if d == INF:
            return -1
        total += d
    return total
