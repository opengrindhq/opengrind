def has_groups_size_x(deck: list[int]) -> bool:
    counts = {}
    for card in deck:
        counts[card] = counts.get(card, 0) + 1
    for size in range(2, len(deck) + 1):
        fits = True
        for count in counts.values():
            left = count % size
            if left > 0:
                fits = False
                break
        if fits:
            return True
    return False
