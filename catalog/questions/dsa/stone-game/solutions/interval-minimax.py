def stone_game(piles: list[int]) -> bool:
    n = len(piles)
    # best[i][j]: the most the player to move can finish ahead by on the stretch piles[i..j].
    best = [[0] * n for _ in range(n)]
    for i in range(n):
        best[i][i] = piles[i]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            # After a take, the other player moves next, and their lead on the rest counts against this one.
            after_left = best[i + 1][j]
            after_right = best[i][j - 1]
            take_left = piles[i] - after_left
            take_right = piles[j] - after_right
            best[i][j] = max(take_left, take_right)
    return best[0][n - 1] > 0
