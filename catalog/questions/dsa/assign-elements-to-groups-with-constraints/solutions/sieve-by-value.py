def assign_elements(groups: list[int], elements: list[int]) -> list[int]:
    limit = max(groups)
    inf = len(elements)
    # first[v]: the smallest index of an element with value v
    first = [inf] * (limit + 1)
    for j, e in enumerate(elements):
        if e <= limit and first[e] == inf:
            first[e] = j
    # best[s]: the smallest index of an element that divides group size s
    best = [inf] * (limit + 1)
    for d in range(1, limit + 1):
        j = first[d]
        if j == inf:
            continue
        for s in range(d, limit + 1, d):
            if best[s] > j:
                best[s] = j
    return [best[g] if best[g] < inf else -1 for g in groups]
