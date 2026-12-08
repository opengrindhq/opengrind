def minimum_removal(beans: list[int]) -> int:
    beans = sorted(beans)
    total = sum(beans)
    n = len(beans)
    # Bags before index i are emptied; bags from index i onward are trimmed down to beans[i].
    return min(total - (n - i) * size for i, size in enumerate(beans))
