def last_stone_weight(stones: list[int]) -> int:
    # Wrong on purpose: deal the heaviest stones first, each onto the lighter pile.
    a = b = 0
    for w in sorted(stones, reverse=True):
        if a <= b:
            a += w
        else:
            b += w
    return abs(a - b)
