def find_winners(matches: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: every player who ever won is listed as unbeaten, even after a later loss.
    losses = {}
    for winner, loser in matches:
        losses[loser] = losses.get(loser, 0) + 1
    zero = sorted({winner for winner, _ in matches})
    one = sorted(p for p, lost in losses.items() if lost == 1)
    return [zero, one]
