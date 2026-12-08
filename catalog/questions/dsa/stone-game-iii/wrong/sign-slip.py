def stone_game_iii(values: list[int]) -> str:
    # Wrong on purpose: adds the rest of the game's lead instead of subtracting it, as if the other player's gain helped.
    n = len(values)
    rest = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        rest[i] = rest[i + 1] + values[i]
    lead = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        lead[i] = max(
            rest[i] - rest[i + take] + lead[i + take]
            for take in range(1, 4)
            if i + take <= n
        )
    if lead[0] > 0:
        return "Alice"
    if lead[0] < 0:
        return "Bob"
    return "Tie"
