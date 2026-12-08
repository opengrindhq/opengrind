def minimum_card_pickup(cards: list[int]) -> int:
    last_seen = {}
    best = -1
    for j, value in enumerate(cards):
        if value in last_seen:
            run = j - last_seen[value] + 1
            if best == -1 or run < best:
                best = run
        last_seen[value] = j
    return best
