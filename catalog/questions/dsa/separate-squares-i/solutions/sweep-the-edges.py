def separate_squares(squares: list[list[int]]) -> float:
    # The width the line cuts through changes only at the bottom and top edges of the squares.
    total = 0
    width_change = {}
    for _, y, side in squares:
        total += side * side
        width_change[y] = width_change.get(y, 0) + side
        width_change[y + side] = width_change.get(y + side, 0) - side
    heights = sorted(width_change)
    width = 0
    below = 0
    for i in range(len(heights) - 1):
        y = heights[i]
        width += width_change[y]
        gain = width * (heights[i + 1] - y)
        if 2 * (below + gain) >= total:
            return y + (total - 2 * below) / (2 * width)
        below += gain
    return float(heights[-1])
