def least_hamming_distance(source: list[int], target: list[int], allowed_swaps: list[list[int]]) -> int:
    n = len(source)
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in allowed_swaps:
        ra, rb = find(a), find(b)
        parent[ra] = rb
    group = [find(i) for i in range(n)]

    # How many copies of each value the source offers inside each group.
    available: dict[tuple[int, int], int] = {}
    for i, value in enumerate(source):
        key = (group[i], value)
        available[key] = available.get(key, 0) + 1

    matched = 0
    for i, value in enumerate(target):
        key = (group[i], value)
        copies = available.get(key, 0)
        if copies > 0:
            available[key] = copies - 1  # this copy is used up
            matched += 1
    return n - matched
