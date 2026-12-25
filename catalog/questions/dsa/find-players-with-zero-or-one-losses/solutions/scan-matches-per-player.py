def find_winners(matches: list[list[int]]) -> list[list[int]]:
    players = sorted({player for match in matches for player in match})
    zero, one = [], []
    for player in players:
        lost = 0
        for _, loser in matches:
            if loser == player:
                lost += 1
        if lost == 0:
            zero.append(player)
        elif lost == 1:
            one.append(player)
    return [zero, one]
