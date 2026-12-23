def last_stone_weight(stones: list[int]) -> int:
    pile = list(stones)
    while len(pile) > 1:
        ordered = sorted(pile, reverse=True)  # the whole pile again, heaviest first
        heavier = ordered[0]
        lighter = ordered[1]
        leftover = heavier - lighter
        pile = ordered[2:]
        if leftover > 0:
            pile.append(leftover)
    return pile[0] if pile else 0
