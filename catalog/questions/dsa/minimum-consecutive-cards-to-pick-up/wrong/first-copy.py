def minimum_card_pickup(cards):
    # Wrong on purpose: every later match is measured against the first card with that value.
    first_seen = {}
    best = -1
    for j, value in enumerate(cards):
        if value in first_seen:
            run = j - first_seen[value] + 1
            if best == -1 or run < best:
                best = run
        else:
            first_seen[value] = j
    return best
