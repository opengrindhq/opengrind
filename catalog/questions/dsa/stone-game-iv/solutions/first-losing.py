import math


def winner_square_game(n):
    wins = [False] * (n + 1)
    squares = [s * s for s in range(1, math.isqrt(n) + 1)]
    for i in range(1, n + 1):
        for sq in squares:
            if sq > i:
                break
            if not wins[i - sq]:
                wins[i] = True
                break
    return wins[n]
