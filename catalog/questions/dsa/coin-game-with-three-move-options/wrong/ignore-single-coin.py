def coin_game_winner(n: int, a: int, b: int) -> int:
    # Wrong on purpose: forgets that a player may take exactly one coin.
    wins = [False] * (n + 1)
    for pile in range(1, n + 1):
        win = False
        for move in (a, b):
            left = pile - move
            if left >= 0 and not wins[left]:
                win = True
                break
        wins[pile] = win
    return 1 if wins[n] else 0
