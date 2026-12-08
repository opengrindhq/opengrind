def coin_game_winner(n: int, a: int, b: int) -> int:
    win = [False] * (n + 1)
    for m in range(1, n + 1):
        for move in (1, a, b):
            if move <= m and not win[m - move]:
                win[m] = True
                break
    return 1 if win[n] else 0
