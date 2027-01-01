import math


def closest_squares(numbers: list[int]) -> list[list[int]]:
    result = []
    for n in numbers:
        low = math.isqrt(n)
        high = low + 1
        below = low * low
        above = high * high
        down = n - below
        up = above - n
        if down <= up:
            result.append([below, down])
        else:
            result.append([above, up])
    return result
