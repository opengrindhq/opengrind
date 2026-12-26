def count_complete_components(n: int, edges: list[list[int]]) -> int:
    parent = list(range(n))
    group_size = [1] * n

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in edges:
        ra, rb = find(a), find(b)
        if ra != rb:
            if group_size[ra] < group_size[rb]:
                ra, rb = rb, ra
            parent[rb] = ra
            group_size[ra] += group_size[rb]

    link_count = [0] * n
    for a, b in edges:
        root = find(a)
        link_count[root] += 1

    complete = 0
    for v in range(n):
        if find(v) == v:
            k = group_size[v]
            pairs = k * (k - 1) // 2
            if link_count[v] == pairs:
                complete += 1
    return complete
