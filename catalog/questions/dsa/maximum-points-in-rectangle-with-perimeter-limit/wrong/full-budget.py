def max_points(xs: list[int], ys: list[int], perimeter: int) -> int:
    # Wrong on purpose: the full perimeter is used as the budget for width plus height.
    half = perimeter
    order = sorted(range(len(xs)), key=lambda i: ys[i])
    columns = sorted(set(xs))
    best = 0
    for i, left in enumerate(columns):
        for right in columns[i:]:
            room = half - (right - left)
            if room < 0:
                break
            band = [ys[k] for k in order if left <= xs[k] <= right]
            low = 0
            for high in range(len(band)):
                while band[high] - band[low] > room:
                    low += 1
                best = max(best, high - low + 1)
    return best
