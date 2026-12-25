def minimum_card_pickup(cards: list[int]) -> int:
    last_at = {}
    best = -1
    for j, value in enumerate(cards):
        last = last_at.get(value)  # the nearest earlier card with this value, if any
        if last is not None:
            length = j - last + 1
            if best == -1 or length < best:
                best = length
        last_at[value] = j
    return best
