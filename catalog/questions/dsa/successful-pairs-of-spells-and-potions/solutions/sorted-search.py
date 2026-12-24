def successful_pairs(spells: list[int], potions: list[int], success: int) -> list[int]:
    ordered = sorted(potions)
    m = len(ordered)
    counts = []
    for spell in spells:
        # Find the first potion, in strength order, whose product with this spell reaches the target.
        lo, hi = 0, m
        while lo < hi:
            mid = (lo + hi) // 2
            product = spell * ordered[mid]
            if product >= success:
                hi = mid
            else:
                lo = mid + 1
        counts.append(m - lo)
    return counts
