def count_squares(xs: list[int], ys: list[int]) -> int:
    # Wrong on purpose: only counts squares whose sides run along the axes.
    pts = set(zip(xs, ys))
    count = 0
    for x, y in pts:
        for u, v in pts:
            if v == y and u > x:
                d = u - x
                if (x, y + d) in pts and (u, y + d) in pts:
                    count += 1
    return count
