def is_n_straight_hand(hand: list[int], group_size: int) -> bool:
    # Wrong on purpose: treats every number as one card, so a second copy is lost.
    if len(hand) % group_size != 0:
        return False
    remaining = set(hand)
    for start in sorted(remaining):
        if start not in remaining:
            continue
        for value in range(start, start + group_size):
            if value not in remaining:
                return False
            remaining.discard(value)
    return True
