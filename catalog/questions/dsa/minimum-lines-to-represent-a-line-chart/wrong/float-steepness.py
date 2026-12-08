def minimum_lines(stock_prices: list[list[int]]) -> int:
    # Wrong on purpose: compares steepnesses as floating-point quotients.
    points = sorted(stock_prices)
    if len(points) <= 1:
        return 0
    lines = 1
    for i in range(2, len(points)):
        x0, y0 = points[i - 2]
        x1, y1 = points[i - 1]
        x2, y2 = points[i]
        if (y1 - y0) / (x1 - x0) != (y2 - y1) / (x2 - x1):
            lines += 1
    return lines
