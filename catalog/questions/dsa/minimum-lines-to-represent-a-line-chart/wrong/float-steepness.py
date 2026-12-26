def minimum_lines(stock_prices: list[list[int]]) -> int:
    # Wrong on purpose: divides for each steepness, so two that nearly match can round to one decimal.
    points = sorted(stock_prices)
    if len(points) <= 1:
        return 0
    lines = 1
    for i in range(2, len(points)):
        x0, y0 = points[i - 2]
        x1, y1 = points[i - 1]
        x2, y2 = points[i]
        rise_before, run_before = y1 - y0, x1 - x0
        rise_now, run_now = y2 - y1, x2 - x1
        steepness_before = rise_before / run_before
        steepness_now = rise_now / run_now
        if steepness_before != steepness_now:
            lines += 1
    return lines
