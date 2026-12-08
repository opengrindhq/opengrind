def count_strong_components(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: ignores edge directions, so a one-way link joins two groups that cannot reach back.
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in edges:
        parent[find(a)] = find(b)
    return sum(1 for v in range(n) if find(v) == v)
