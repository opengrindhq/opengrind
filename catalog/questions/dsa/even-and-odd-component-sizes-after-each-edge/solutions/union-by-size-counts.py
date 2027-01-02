def size_gap_after_edges(n: int, edges: list[list[int]]) -> list[int]:
    parent = list(range(n))
    size = [1] * n
    def root_of(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x
    even = 0
    odd = 0
    gap = 0
    result = []
    for u, v in edges:
        a, b = root_of(u), root_of(v)
        if a != b:
            # Only groups of at least two cities are in the counters, so only those come out.
            for r in (a, b):
                if size[r] >= 2:
                    if size[r] % 2 == 0:
                        even -= 1
                    else:
                        odd -= 1
            if size[a] < size[b]:
                a, b = b, a
            kept, moved = size[a], size[b]
            merged = kept + moved
            parent[b] = a
            size[a] = merged
            if merged % 2 == 0:
                even += 1
            else:
                odd += 1
        gap = abs(even - odd)
        result.append(gap)
    return result
