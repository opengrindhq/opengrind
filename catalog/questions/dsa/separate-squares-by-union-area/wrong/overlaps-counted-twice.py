def separate_squares(squares: list[list[int]]) -> float:
    # Wrong on purpose: every square's width is added up, so overlapping parts count twice.
    heights = sorted({y for _, y, _ in squares} | {y + side for _, y, side in squares})
    slabs = []
    for bottom, top in zip(heights, heights[1:]):
        width = sum(side for x, y, side in squares if y <= bottom and top <= y + side)
        slabs.append((bottom, top, width))
    total = sum(width * (top - bottom) for bottom, top, width in slabs)
    below = 0
    for bottom, top, width in slabs:
        area = width * (top - bottom)
        if 2 * (below + area) >= total:
            return bottom + (total - 2 * below) / (2 * width)
        below += area
    return float(heights[-1])
