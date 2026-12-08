def count_distributions(n: int) -> int:
    # Wrong on purpose: removes the tied-for-top splits but forgets the all-equal split.
    if n < 3:
        return 0
    total = (n - 1) * (n - 2) // 2
    low = n // 3 + 1
    high = (n - 1) // 2
    ties = max(0, high - low + 1)
    return total - 3 * ties
