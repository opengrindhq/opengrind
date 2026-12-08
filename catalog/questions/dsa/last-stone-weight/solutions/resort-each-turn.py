def last_stone_weight(stones: list[int]) -> int:
    pile = list(stones)
    while len(pile) > 1:
        pile.sort()
        heavier = pile.pop()
        lighter = pile.pop()
        if heavier != lighter:
            pile.append(heavier - lighter)
    return pile[0] if pile else 0
