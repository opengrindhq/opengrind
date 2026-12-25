def stone_game_iii(values: list[int]) -> str:
    # Wrong on purpose: each turn takes the 1 to 3 piles with the largest total, ignoring what is left for the other player.
    n = len(values)
    i = 0
    alice = 0
    bob = 0
    turn = 0
    while i < n:
        take = max(
            (t for t in range(1, 4) if i + t <= n),
            key=lambda t: (sum(values[i:i + t]), -t),
        )
        gain = sum(values[i:i + take])
        if turn == 0:
            alice += gain
        else:
            bob += gain
        i += take
        turn = 1 - turn
    if alice > bob:
        return "Alice"
    if alice < bob:
        return "Bob"
    return "Tie"
