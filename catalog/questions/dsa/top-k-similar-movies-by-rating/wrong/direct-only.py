def top_k_similar(ratings: list[int], edges: list[list[int]], target: int, k: int) -> list[int]:
    # Wrong on purpose: only movies linked to the target by a single edge count.
    found = []
    for a, b in edges:
        if a == target and b not in found:
            found.append(b)
        elif b == target and a not in found:
            found.append(a)
    found.sort(key=lambda m: (-ratings[m], m))
    return found[:k]
