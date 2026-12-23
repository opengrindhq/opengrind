def minimum_cost(n, edges):
    parent = list(range(n + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    roads = sorted(edges, key=lambda road: road[2])
    total = 0
    joined = 0
    for u, v, cost in roads:
        root_u, root_v = find(u), find(v)
        if root_u != root_v:
            parent[root_u] = root_v
            total += cost
            joined += 1
            if joined == n - 1:
                break
    return total if joined == n - 1 else -1
