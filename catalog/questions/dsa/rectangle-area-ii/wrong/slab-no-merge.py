def rectangle_area(rectangles: list[list[int]]) -> int:
    # Wrong on purpose: inside each strip the heights of the covering rectangles are added up, never merged.
    MOD = 10**9 + 7
    xs = sorted({x for x1, _, x2, _ in rectangles for x in (x1, x2)})
    total = 0
    for left, right in zip(xs, xs[1:]):
        covered = sum(y2 - y1 for x1, y1, x2, y2 in rectangles if x1 <= left and right <= x2)
        total += (right - left) * covered
    return total % MOD
