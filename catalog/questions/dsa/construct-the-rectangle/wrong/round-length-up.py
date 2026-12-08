from math import isqrt


def construct_rectangle(area: int) -> list[int]:
    # Wrong on purpose: takes the root as the width without checking it divides the area.
    width = isqrt(area)
    return [(area + width - 1) // width, width]
