def find_winners(matches: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: a player with any loss goes in the second list, even after two or more losses.
    losses = {}
    for winner, loser in matches:
        losses.setdefault(winner, 0)
        losses[loser] = losses.get(loser, 0) + 1
    zero = sorted(p for p, lost in losses.items() if lost == 0)
    one = sorted(p for p, lost in losses.items() if lost >= 1)
    return [zero, one]
