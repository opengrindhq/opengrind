def top_k_similar(ratings: list[int], edges: list[list[int]], target: int, k: int) -> list[int]:
    linked = []
    for a, b in edges:
        if a == target:
            linked.append(b)
        elif b == target:
            linked.append(a)
    ranked = sorted(linked, key=lambda v: (-ratings[v], v))
    best = ranked[:k]
    return best
