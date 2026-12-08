def stone_game_ii(piles: list[int]) -> int:
    n = len(piles)
    rest = [0] * (n + 1)  # rest[i]: stones in piles i onward
    for i in range(n - 1, -1, -1):
        rest[i] = rest[i + 1] + piles[i]
    # best[i][m]: the most stones the player to move gets from pile i onward, when the limit is m
    best = [[0] * (n + 2) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for m in range(1, n + 1):
            top = 0
            for x in range(1, min(2 * m, n - i) + 1):
                # The other player then collects best[i + x][...] from what is left, so this player keeps the rest.
                top = max(top, rest[i] - best[i + x][max(m, x)])
            best[i][m] = top
    return best[0][1]
