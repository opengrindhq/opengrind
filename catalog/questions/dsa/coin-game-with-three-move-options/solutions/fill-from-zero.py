def coin_game_winner(n: int, a: int, b: int) -> int:
    # wins[pile] says whether the player to move wins. With 0 coins there is no move, so that is a loss.
    wins = [False] * (n + 1)
    for pile in range(1, n + 1):
        win = False
        for move in (1, a, b):
            left = pile - move
            if left >= 0 and not wins[left]:
                win = True
                break
        wins[pile] = win
    return 1 if wins[n] else 0
