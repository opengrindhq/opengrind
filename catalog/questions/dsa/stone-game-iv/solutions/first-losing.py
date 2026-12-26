import math


def winner_square_game(n):
    wins = [False] * (n + 1)
    squares = [s * s for s in range(1, math.isqrt(n) + 1)]
    for i in range(1, n + 1):
        win = False
        for sq in squares:
            if sq > i:
                break
            left = i - sq
            if not wins[left]:
                win = True
                break
        wins[i] = win
    return wins[n]
