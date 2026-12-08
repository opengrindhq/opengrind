def minimum_cost(n, edges):
    parent = list(range(n + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    total = 0
    joined = 0
    for u, v, cost in sorted(edges, key=lambda road: road[2]):
        a, b = find(u), find(v)
        if a != b:
            parent[a] = b
            total += cost
            joined += 1
            if joined == n - 1:
                break
    return total if joined == n - 1 else -1
