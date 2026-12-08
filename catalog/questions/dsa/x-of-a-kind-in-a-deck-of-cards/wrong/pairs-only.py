def has_groups_size_x(deck: list[int]) -> bool:
    # Wrong on purpose: only groups of two are ever tried.
    counts = {}
    for card in deck:
        counts[card] = counts.get(card, 0) + 1
    return all(c % 2 == 0 for c in counts.values())
