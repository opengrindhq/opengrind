def stone_game_iii(values: list[int]) -> str:
    # Wrong on purpose: each turn takes the 1 to 3 piles with the largest total, ignoring what is left for the other player.
    n = len(values)
    i = 0
    diff = 0
    turn = 1
    while i < n:
        take = max(
            (t for t in range(1, 4) if i + t <= n),
            key=lambda t: (sum(values[i:i + t]), -t),
        )
        diff += turn * sum(values[i:i + take])
        i += take
        turn = -turn
    if diff > 0:
        return "Alice"
    if diff < 0:
        return "Bob"
    return "Tie"
