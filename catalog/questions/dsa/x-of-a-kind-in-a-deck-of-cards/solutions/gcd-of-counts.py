def has_groups_size_x(deck: list[int]) -> bool:
    counts = {}
    for card in deck:
        counts[card] = counts.get(card, 0) + 1
    # Fold the counts into their greatest common divisor, the biggest size that divides them all.
    g = 0
    for c in counts.values():
        a, b = g, c
        while b:
            a, b = b, a % b
        g = a
    return g >= 2
