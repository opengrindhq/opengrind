def slope_extremes(points: list[list[int]]) -> list[int]:
    # Wrong on purpose: compares each slope as a decimal, which can round two different slopes to the same value.
    slopes = [(points[i + 1][1] - points[i][1]) / (points[i + 1][0] - points[i][0]) for i in range(len(points) - 1)]
    hi = max(range(len(slopes)), key=lambda i: slopes[i])
    lo = min(range(len(slopes)), key=lambda i: slopes[i])
    return [hi, lo]
