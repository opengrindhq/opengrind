def successful_pairs(spells: list[int], potions: list[int], success: int) -> list[int]:
    counts = []
    for spell in spells:
        total = 0
        for potion in potions:
            if spell * potion >= success:
                total += 1
        counts.append(total)
    return counts
