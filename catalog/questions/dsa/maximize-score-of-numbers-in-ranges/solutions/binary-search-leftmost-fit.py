def max_possible_score(start: list[int], d: int) -> int:
    points = sorted(start)
    n = len(points)
    low, high = 0, (points[-1] + d - points[0]) // (n - 1)
    while low < high:
        gap = (low + high + 1) // 2
        # Place each number as far left as the gap allows, and check it still lies in its range.
        previous, fits = points[0], True
        for s in points[1:]:
            spot = max(s, previous + gap)
            if spot > s + d:
                fits = False
                break
            previous = spot
        if fits:
            low = gap
        else:
            high = gap - 1
    return low
