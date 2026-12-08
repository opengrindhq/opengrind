def construct_rectangle(area: int) -> list[int]:
    best = (area, 1)
    for width in range(1, area + 1):
        if area % width == 0 and width <= area // width:
            best = (area // width, width)
    return list(best)
