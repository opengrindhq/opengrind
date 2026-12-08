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
    result = []
    for u, v in edges:
        a, b = root_of(u), root_of(v)
        if a != b:
            # Only groups of at least two cities are counted; take the two old groups out first.
            for r in (a, b):
                if size[r] >= 2:
                    if size[r] % 2 == 0:
                        even -= 1
                    else:
                        odd -= 1
            if size[a] < size[b]:
                a, b = b, a
            parent[b] = a
            size[a] += size[b]
            if size[a] % 2 == 0:
                even += 1
            else:
                odd += 1
        result.append(abs(even - odd))
    return result
