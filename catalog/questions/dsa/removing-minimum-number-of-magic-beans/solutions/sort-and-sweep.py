def minimum_removal(beans: list[int]) -> int:
    sizes = sorted(beans)
    total = sum(sizes)
    n = len(sizes)
    best = total
    for i in range(n):
        size = sizes[i]
        # Bags before index i are emptied; bags from index i onward are trimmed down to size.
        count = n - i
        kept = count * size
        cost = total - kept
        best = min(best, cost)
    return best
