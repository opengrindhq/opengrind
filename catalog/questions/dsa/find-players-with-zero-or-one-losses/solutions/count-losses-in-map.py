def find_winners(matches: list[list[int]]) -> list[list[int]]:
    losses = {}
    for winner, loser in matches:
        losses.setdefault(winner, 0)
        losses[loser] = losses.get(loser, 0) + 1
    players = sorted(losses)
    zero = [p for p in players if losses[p] == 0]
    one = [p for p in players if losses[p] == 1]
    return [zero, one]
