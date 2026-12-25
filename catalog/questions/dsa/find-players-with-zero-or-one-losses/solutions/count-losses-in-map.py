def find_winners(matches: list[list[int]]) -> list[list[int]]:
    losses = {}
    for winner, loser in matches:
        losses.setdefault(winner, 0)
        lost = losses.get(loser, 0) + 1
        losses[loser] = lost
    players = sorted(losses)
    zero, one = [], []
    for player in players:
        total = losses[player]
        if total == 0:
            zero.append(player)
        elif total == 1:
            one.append(player)
    return [zero, one]
