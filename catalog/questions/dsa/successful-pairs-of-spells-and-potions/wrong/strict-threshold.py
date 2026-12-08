def successful_pairs(spells: list[int], potions: list[int], success: int) -> list[int]:
    # Wrong on purpose: needs the product strictly above the target, so an exact match is missed.
    ordered = sorted(potions)
    m = len(ordered)
    counts = []
    for spell in spells:
        lo, hi = 0, m
        while lo < hi:
            mid = (lo + hi) // 2
            if spell * ordered[mid] > success:
                hi = mid
            else:
                lo = mid + 1
        counts.append(m - lo)
    return counts
