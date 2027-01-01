def area_under_curve(xs: list[int], ys: list[int]) -> int:
    total = 0
    i = 0
    for x in range(xs[0], xs[-1]):
        # Step past every edge that ends at or before this strip.
        while xs[i + 1] <= x:
            i += 1
        height = ys[i]
        total += height
    return total
