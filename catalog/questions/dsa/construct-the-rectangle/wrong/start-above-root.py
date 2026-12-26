from math import isqrt


def construct_rectangle(area: int) -> list[int]:
    # Wrong on purpose: starts at the square root rounded up, so the width can come out longer than the length.
    width = isqrt(area)
    if width * width < area:
        width += 1
    while area % width != 0:
        width -= 1
    return [area // width, width]
