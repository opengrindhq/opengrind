def winning_player_count(n: int, pick: list[list[int]]) -> int:
    # Wrong on purpose: adds up a player's balls of every color instead of looking at one color.
    total = [0] * n
    for player, _ in pick:
        total[player] += 1
    return sum(1 for i in range(n) if total[i] > i)
