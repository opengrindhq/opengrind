def find_winners(matches: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: lists players in the order they first appear, not in increasing order.
    losses = {}
    for winner, loser in matches:
        losses.setdefault(winner, 0)
        losses[loser] = losses.get(loser, 0) + 1
    zero = [p for p in losses if losses[p] == 0]
    one = [p for p in losses if losses[p] == 1]
    return [zero, one]
