def stone_game(piles: list[int]) -> bool:
    n = len(piles)
    # best[i][j]: the most the player to move can finish ahead by on the stretch piles[i..j].
    best = [[0] * n for _ in range(n)]
    for i in range(n):
        best[i][i] = piles[i]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            best[i][j] = max(piles[i] - best[i + 1][j], piles[j] - best[i][j - 1])
    return best[0][n - 1] > 0
