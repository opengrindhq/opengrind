def top_k_similar(ratings: list[int], edges: list[list[int]], target: int, k: int) -> list[int]:
    # Wrong on purpose: sorts by rating only, so tied movies keep the order their links were listed in.
    linked = []
    for a, b in edges:
        if a == target:
            linked.append(b)
        elif b == target:
            linked.append(a)
    ranked = sorted(linked, key=lambda v: -ratings[v])
    best = ranked[:k]
    return best
