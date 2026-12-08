def area_under_curve(xs: list[int], ys: list[int]) -> int:
    total = 0
    for i in range(len(xs) - 1):
        total += (xs[i + 1] - xs[i]) * ys[i]
    return total
