def minimum_lines(stock_prices: list[list[int]]) -> int:
    # Wrong on purpose: every later step is compared with the first step only, not the one before it.
    points = sorted(stock_prices)
    if len(points) <= 1:
        return 0
    x0, y0 = points[0]
    x1, y1 = points[1]
    rise_first, run_first = y1 - y0, x1 - x0
    lines = 1
    for i in range(2, len(points)):
        x2, y2 = points[i - 1]
        x3, y3 = points[i]
        rise_now, run_now = y3 - y2, x3 - x2
        height_first = rise_first * run_now
        height_now = rise_now * run_first
        if height_first != height_now:
            lines += 1
    return lines
