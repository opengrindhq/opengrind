import math


def winner_square_game(n):
    wins = [False] * (n + 1)
    for i in range(1, n + 1):
        # Tries every number of stones from 1 to i, and keeps the ones that are perfect squares.
        win = False
        for k in range(1, i + 1):
            if math.isqrt(k) ** 2 == k:
                left = i - k
                if not wins[left]:
                    win = True
        wins[i] = win
    return wins[n]
