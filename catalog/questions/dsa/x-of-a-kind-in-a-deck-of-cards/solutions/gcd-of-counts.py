def has_groups_size_x(deck: list[int]) -> bool:
    counts = {}
    for card in deck:
        counts[card] = counts.get(card, 0) + 1
    # Fold the counts into their greatest common divisor, the biggest size that divides them all.
    g = 0
    for count in counts.values():
        a, b = g, count
        while b > 0:
            left = a % b
            a = b
            b = left
        g = a
    return g >= 2
