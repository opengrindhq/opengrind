def has_groups_size_x(deck: list[int]) -> bool:
    counts = {}
    for card in deck:
        counts[card] = counts.get(card, 0) + 1
    for x in range(2, len(deck) + 1):
        if all(c % x == 0 for c in counts.values()):
            return True
    return False
