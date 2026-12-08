def least_hamming_distance(source: list[int], target: list[int], allowed_swaps: list[list[int]]) -> int:
    # Wrong on purpose: a value is available in its group no matter how many copies the group holds.
    n = len(source)
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in allowed_swaps:
        parent[find(a)] = find(b)

    pools: dict[int, set[int]] = {}
    for i, value in enumerate(source):
        pools.setdefault(find(i), set()).add(value)
    matched = 0
    for i, value in enumerate(target):
        if value in pools.get(find(i), set()):
            matched += 1
    return n - matched
