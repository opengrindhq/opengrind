def separate_squares(squares: list[list[int]]) -> float:
    # The width the line cuts through changes only at the bottom and top edges of the squares.
    total = 0
    width_change = {}
    for _, bottom, side in squares:
        top = bottom + side
        total += side * side
        width_change[bottom] = width_change.get(bottom, 0) + side
        width_change[top] = width_change.get(top, 0) - side
    heights = sorted(width_change)
    half = total / 2
    width = 0
    below = 0
    for i in range(len(heights) - 1):
        low, high = heights[i], heights[i + 1]
        change = width_change[low]
        width += change
        tall = high - low
        gain = width * tall
        if below + gain >= half:
            # Half is reached inside this stretch, where the area grows by `width` for each unit up.
            missing = half - below
            climb = missing / width
            line = low + climb
            return line
        below += gain
    return float(heights[-1])
