def final_x(start: int, props: list[list[int]]) -> int:
    # Wrong on purpose: lands on the lowest prop under the object, not the highest.
    x = start
    top = 10**9
    while True:
        best = None
        for x1, y1, x2, y2 in props:
            if not x1 <= x <= x2:
                continue
            den = x2 - x1
            num = y1 * den + (y2 - y1) * (x - x1)
            if num >= top * den:
                continue
            if best is None or num * best[1] < best[0] * den:
                best = (num, den, x1, y1, x2, y2)
        if best is None:
            return x
        _, _, x1, y1, x2, y2 = best
        if y1 <= y2:
            x, top = x1, y1
        else:
            x, top = x2, y2
