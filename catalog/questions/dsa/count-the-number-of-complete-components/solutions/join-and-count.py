def count_complete_components(n: int, edges: list[list[int]]) -> int:
    parent = list(range(n))
    size = [1] * n

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in edges:
        ra, rb = find(a), find(b)
        if ra != rb:
            if size[ra] < size[rb]:
                ra, rb = rb, ra
            parent[rb] = ra
            size[ra] += size[rb]

    edge_total = [0] * n
    for a, b in edges:
        edge_total[find(a)] += 1

    complete = 0
    for v in range(n):
        if find(v) == v:
            k = size[v]
            if edge_total[v] == k * (k - 1) // 2:
                complete += 1
    return complete
