def successful_pairs(spells: list[int], potions: list[int], success: int) -> list[int]:
    # Wrong on purpose: binary searches the potions as given, without sorting them first.
    m = len(potions)
    counts = []
    for spell in spells:
        lo, hi = 0, m
        while lo < hi:
            mid = (lo + hi) // 2
            if spell * potions[mid] >= success:
                hi = mid
            else:
                lo = mid + 1
        counts.append(m - lo)
    return counts
