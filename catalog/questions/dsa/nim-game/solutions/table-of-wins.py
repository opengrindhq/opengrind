def can_win_nim(n: int) -> bool:
    wins = [False]  # facing 0 stones: the other player just took the last one
    for pile in range(1, n + 1):
        win = False
        for take in range(1, min(pile, 3) + 1):
            left = pile - take
            if not wins[left]:
                win = True
                break
        wins.append(win)
    return wins[n]
