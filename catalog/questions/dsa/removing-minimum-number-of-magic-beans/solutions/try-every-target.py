def minimum_removal(beans: list[int]) -> int:
    best = None
    for target in set(beans):
        # Bags below the target are emptied; bags above it are trimmed down to it.
        cost = sum(b if b < target else b - target for b in beans)
        best = cost if best is None else min(best, cost)
    return best
