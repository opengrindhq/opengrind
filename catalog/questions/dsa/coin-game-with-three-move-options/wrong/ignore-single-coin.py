def coin_game_winner(n: int, a: int, b: int) -> int:
    # Wrong on purpose: forgets that a player may take exactly one coin.
    win = [False] * (n + 1)
    for m in range(1, n + 1):
        for move in (a, b):
            if move <= m and not win[m - move]:
                win[m] = True
                break
    return 1 if win[n] else 0
