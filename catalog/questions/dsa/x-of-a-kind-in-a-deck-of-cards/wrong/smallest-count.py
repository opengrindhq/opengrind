def has_groups_size_x(deck: list[int]) -> bool:
    # Wrong on purpose: only checks that the smallest count is big enough, never divisibility.
    counts = {}
    for card in deck:
        counts[card] = counts.get(card, 0) + 1
    return min(counts.values()) >= 2
