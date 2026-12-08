from math import isqrt


def construct_rectangle(area: int) -> list[int]:
    width = isqrt(area)
    while area % width != 0:
        width -= 1
    return [area // width, width]
