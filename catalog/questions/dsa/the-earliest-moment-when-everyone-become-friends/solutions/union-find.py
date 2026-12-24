def earliest_acquaintance(n: int, logs: list[list[int]]) -> int:
    parent = list(range(n))

    def root(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    groups = n
    ordered = sorted(logs)
    for stamp, a, b in ordered:
        root_a, root_b = root(a), root(b)
        if root_a != root_b:
            parent[root_a] = root_b
            groups -= 1
            if groups == 1:
                return stamp
    return -1
