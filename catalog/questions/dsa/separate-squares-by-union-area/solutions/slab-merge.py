def separate_squares(squares: list[list[int]]) -> float:
    # Cut the height at every square edge. For each slab, find the covered width by merging the
    # x intervals of the squares that span it, from scratch.
    heights = sorted({y for _, y, _ in squares} | {y + side for _, y, side in squares})
    slabs = []
    for bottom, top in zip(heights, heights[1:]):
        spans = sorted((x, x + side) for x, y, side in squares if y <= bottom and top <= y + side)
        width = 0
        start, end = None, None
        for a, b in spans:
            if end is None or a > end:
                if end is not None:
                    width += end - start
                start, end = a, b
            else:
                end = max(end, b)
        if end is not None:
            width += end - start
        slabs.append((bottom, top, width))
    total = sum(width * (top - bottom) for bottom, top, width in slabs)
    below = 0
    for bottom, top, width in slabs:
        area = width * (top - bottom)
        if 2 * (below + area) >= total:
            return bottom + (total - 2 * below) / (2 * width)
        below += area
    return float(heights[-1])
