def construct_rectangle(area: int) -> list[int]:
    best = (area, 1)
    for width in range(1, area + 1):
        remainder = area % width
        if remainder == 0:
            length = area // width
            if width <= length:
                best = (length, width)
    return list(best)
