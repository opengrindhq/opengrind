def winning_player_count(n: int, pick: list[list[int]]) -> int:
    winners = 0
    for i in range(n):
        held = [0] * 11  # how many balls of each color player i holds
        for player, color in pick:
            if player == i:
                held[color] += 1
        best = max(held)
        if best > i:
            winners += 1
    return winners
