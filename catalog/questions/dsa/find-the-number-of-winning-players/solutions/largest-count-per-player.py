def winning_player_count(n: int, pick: list[list[int]]) -> int:
    counts = {}
    for player, color in pick:
        counts[(player, color)] = counts.get((player, color), 0) + 1
    best = [0] * n
    for (player, _), held in counts.items():
        best[player] = max(best[player], held)
    # A player wins when they hold more balls of one color than their own number.
    return sum(1 for i in range(n) if best[i] > i)
