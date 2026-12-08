def find_winners(matches: list[list[int]]) -> list[list[int]]:
    players = sorted({p for match in matches for p in match})
    zero, one = [], []
    for p in players:
        lost = 0
        for _, loser in matches:
            if loser == p:
                lost += 1
        if lost == 0:
            zero.append(p)
        elif lost == 1:
            one.append(p)
    return [zero, one]
