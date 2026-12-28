def separate_squares(squares: list[list[int]]) -> float:
    # Cut the plane at every bottom and top edge. No square starts or ends inside a band between two cuts.
    heights = sorted({y for _, y, _ in squares} | {y + side for _, y, side in squares})
    bands = []  # (bottom, top, covered width)
    total = 0
    for bottom, top in zip(heights, heights[1:]):
        spans = sorted((x, x + side) for x, y, side in squares if y <= bottom and top <= y + side)
        # Join the spans that overlap or touch into blocks, and add up the blocks' widths.
        width = 0
        start = end = None
        for left, right in spans:
            if end is None or left > end:
                if end is not None:
                    width += end - start
                start, end = left, right
            else:
                end = max(end, right)
        if end is not None:
            width += end - start
        tall = top - bottom
        area = width * tall
        total += area
        bands.append((bottom, top, width))
    # Climb the bands until half of the covered area is below, then solve inside that band.
    half = total / 2
    below = 0
    for low, high, covered in bands:
        gain = covered * (high - low)
        if below + gain >= half:
            missing = half - below
            height = low + missing / covered
            return height
        below += gain
    return float(heights[-1])
