def rectangle_area(rectangles: list[list[int]]) -> int:
    MOD = 10**9 + 7
    xs = sorted({x for x1, _, x2, _ in rectangles for x in (x1, x2)})
    total = 0
    for left, right in zip(xs, xs[1:]):
        width = right - left
        spans = sorted((y1, y2) for x1, y1, x2, y2 in rectangles if x1 <= left and right <= x2)
        covered = 0
        low = high = None
        for y1, y2 in spans:
            if high is None or y1 > high:
                if high is not None:
                    covered += high - low
                low, high = y1, y2
            else:
                high = max(high, y2)
        if high is not None:
            covered += high - low
        strip_area = width * covered
        total += strip_area
    return total % MOD
