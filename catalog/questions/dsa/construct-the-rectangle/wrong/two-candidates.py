from math import isqrt


def construct_rectangle(area: int) -> list[int]:
    # Wrong on purpose: tries only the root and the value just below it.
    width = isqrt(area)
    if area % width != 0:
        width -= 1
    return [area // width, width]
