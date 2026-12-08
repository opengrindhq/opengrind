import math


def closest_squares(numbers: list[int]) -> list[list[int]]:
    result = []
    for n in numbers:
        low = math.isqrt(n)
        high = low + 1
        down = n - low * low
        up = high * high - n
        if down <= up:
            result.append([low * low, down])
        else:
            result.append([high * high, up])
    return result
