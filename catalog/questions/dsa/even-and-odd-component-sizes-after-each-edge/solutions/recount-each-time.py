def size_gap_after_edges(n: int, edges: list[list[int]]) -> list[int]:
    group = list(range(n))
    result = []
    for u, v in edges:
        kept, old = group[u], group[v]
        if kept != old:
            for city in range(n):
                if group[city] == old:
                    group[city] = kept
        # Count every group again from the labels.
        size = [0] * n
        for city in range(n):
            size[group[city]] += 1
        even = 0
        odd = 0
        for count in size:
            if count >= 2:
                if count % 2 == 0:
                    even += 1
                else:
                    odd += 1
        gap = abs(even - odd)
        result.append(gap)
    return result
