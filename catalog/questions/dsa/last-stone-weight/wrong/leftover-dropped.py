def last_stone_weight(stones: list[int]) -> int:
    # Wrong on purpose: when two stones differ, the leftover weight is never put back on the pile.
    pile = sorted(stones)
    while len(pile) > 1:
        heavier = pile.pop()
        lighter = pile.pop()
        if heavier != lighter:
            pass
    return pile[0] if pile else 0
