def max_points(xs: list[int], ys: list[int], perimeter: int) -> int:
    half = perimeter // 2                            # width + height may use this much
    points = sorted(zip(xs, ys), key=lambda p: p[1])  # lowest point first
    columns = sorted(set(xs))
    best = 0
    for i in range(len(columns)):
        left = columns[i]
        for j in range(i, len(columns)):
            right = columns[j]
            width = right - left
            room = half - width                      # what is left for the height
            if room < 0:
                break                                # sides further right are wider still
            band = [y for x, y in points if left <= x <= right]
            low = 0
            for high in range(len(band)):
                while band[high] - band[low] > room:
                    low += 1
                count = high - low + 1
                best = max(best, count)
    return best
