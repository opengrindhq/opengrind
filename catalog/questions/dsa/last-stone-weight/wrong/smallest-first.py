def last_stone_weight(stones: list[int]) -> int:
    # Wrong on purpose: always smashes the two lightest stones.
    pile = sorted(stones)
    while len(pile) > 1:
        lighter = pile.pop(0)
        other = pile.pop(0)
        if lighter != other:
            pile.append(other - lighter)
            pile.sort()
    return pile[0] if pile else 0
