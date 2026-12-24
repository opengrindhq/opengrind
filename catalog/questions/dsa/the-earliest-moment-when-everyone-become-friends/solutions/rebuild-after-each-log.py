def earliest_acquaintance(n: int, logs: list[list[int]]) -> int:
    ordered = sorted(logs)
    for end in range(len(ordered)):
        parent = list(range(n))

        def root(x: int) -> int:
            while parent[x] != x:
                x = parent[x]
            return x

        groups = n
        for stamp, a, b in ordered[: end + 1]:
            root_a, root_b = root(a), root(b)
            if root_a != root_b:
                parent[root_a] = root_b
                groups -= 1
        if groups == 1:
            return ordered[end][0]
    return -1
