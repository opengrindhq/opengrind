def minimize_the_difference(mat: list[list[int]], target: int) -> int:
    # Wrong on purpose: totals above the target are dropped, but an overshoot can be the closest one.
    totals = {0}
    for row in mat:
        totals = {t + value for t in totals for value in row if t + value <= target}
    return min((abs(target - t) for t in totals), default=target)
