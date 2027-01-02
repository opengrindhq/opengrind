def winning_player_count(n: int, pick: list[list[int]]) -> int:
    counts = [[0] * 11 for _ in range(n)]  # one row per player, one column per color
    for player, color in pick:
        held = counts[player][color] + 1
        counts[player][color] = held
    winners = 0
    for i in range(n):
        best = max(counts[i])
        # A player wins when they hold more balls of one color than their own number.
        if best > i:
            winners += 1
    return winners
