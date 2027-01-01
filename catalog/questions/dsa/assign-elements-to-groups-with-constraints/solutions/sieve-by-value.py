def assign_elements(groups: list[int], elements: list[int]) -> list[int]:
    limit = max(groups)
    # inf is one past the last index, so it means "no element"
    inf = len(elements)
    # first[v]: the smallest index of an element with value v
    first = [inf] * (limit + 1)
    for j, e in enumerate(elements):
        if e <= limit and first[e] == inf:
            first[e] = j
    # best[s]: the smallest index of an element that divides group size s
    best = [inf] * (limit + 1)
    for d in range(1, limit + 1):
        index = first[d]
        if index == inf:
            continue
        for s in range(d, limit + 1, d):
            if best[s] > index:
                best[s] = index
    out = []
    for g in groups:
        out.append(best[g] if best[g] < inf else -1)
    return out
