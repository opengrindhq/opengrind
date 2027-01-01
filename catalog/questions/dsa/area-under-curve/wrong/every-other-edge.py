def area_under_curve(xs: list[int], ys: list[int]) -> int:
    # Wrong on purpose: assumes flat and vertical edges take turns, so it measures every other edge only.
    total = 0
    for i in range(0, len(xs) - 1, 2):
        width = xs[i + 1] - xs[i]
        area = width * ys[i]
        total += area
    return total
