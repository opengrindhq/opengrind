def least_hamming_distance(source: list[int], target: list[int], allowed_swaps: list[list[int]]) -> int:
    n = len(source)
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in allowed_swaps:
        parent[find(a)] = find(b)

    # How many copies of each value the source offers inside each group.
    available: dict[tuple[int, int], int] = {}
    for i, value in enumerate(source):
        key = (find(i), value)
        available[key] = available.get(key, 0) + 1

    matched = 0
    for i, value in enumerate(target):
        key = (find(i), value)
        if available.get(key, 0) > 0:
            available[key] -= 1
            matched += 1
    return n - matched
