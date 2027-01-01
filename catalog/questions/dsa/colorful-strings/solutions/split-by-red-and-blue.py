from math import comb


def count_strings(n: int, r: int, b: int, g: int) -> int:
    total = 0
    for red in range(r, n - b - g + 1):
        place_red = comb(n, red)  # ways to choose the places for R
        for blue in range(b, n - red - g + 1):
            green = n - red - blue  # G takes every place still open
            place_blue = comb(blue + green, blue)  # ways to choose B's places from those left
            orders = place_red * place_blue
            total += orders
    return total
