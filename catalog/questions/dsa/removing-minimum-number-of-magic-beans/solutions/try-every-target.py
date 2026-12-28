def minimum_removal(beans: list[int]) -> int:
    best = sum(beans)
    for target in set(beans):
        # Bags below the target are emptied; bags above it are trimmed down to it.
        emptied = sum(b for b in beans if b < target)
        trimmed = sum(b - target for b in beans if b > target)
        cost = emptied + trimmed
        best = min(best, cost)
    return best
