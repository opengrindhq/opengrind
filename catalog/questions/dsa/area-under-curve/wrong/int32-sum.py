def area_under_curve(xs: list[int], ys: list[int]) -> int:
    # Wrong on purpose: the running total wraps like a 32-bit signed integer.
    total = 0
    for i in range(len(xs) - 1):
        total += (xs[i + 1] - xs[i]) * ys[i]
        total = (total + 2**31) % 2**32 - 2**31
    return total
