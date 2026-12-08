def stone_game_iii(values: list[int]) -> str:
    n = len(values)
    # rest[i] is the total of the piles from i to the end.
    rest = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        rest[i] = rest[i + 1] + values[i]
    # lead[i] is how far ahead the player to move can finish from pile i onward.
    lead = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        lead[i] = max(
            rest[i] - rest[i + take] - lead[i + take]
            for take in range(1, 4)
            if i + take <= n
        )
    if lead[0] > 0:
        return "Alice"
    if lead[0] < 0:
        return "Bob"
    return "Tie"
