from math import gcd


def set_game_winner(values: list[int]) -> str:
    g = 0
    for v in values:
        g = gcd(g, v)
    # The finished set is every multiple of g up to the largest value; each move adds one of them.
    biggest = max(values)
    finished = biggest // g
    moves = finished - len(values)
    return "Alice" if moves % 2 == 1 else "Bob"
