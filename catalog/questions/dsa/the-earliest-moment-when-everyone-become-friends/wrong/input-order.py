def earliest_acquaintance(n: int, logs: list[list[int]]) -> int:
    # Wrong on purpose: merges in the order the logs are given, without sorting by time.
    parent = list(range(n))

    def root(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    groups = n
    for stamp, a, b in logs:
        ra, rb = root(a), root(b)
        if ra != rb:
            parent[ra] = rb
            groups -= 1
            if groups == 1:
                return stamp
    return -1
