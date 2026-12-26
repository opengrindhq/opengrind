import math


def winner_square_game(n):
    # Wrong on purpose: each player always takes the largest square that fits; whoever takes the last stone wins.
    turn = 0
    while n > 0:
        taken = math.isqrt(n) ** 2
        n -= taken
        turn ^= 1
    return turn == 1
