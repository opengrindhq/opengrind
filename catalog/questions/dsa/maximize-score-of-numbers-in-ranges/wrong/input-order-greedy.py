def max_possible_score(start: list[int], d: int) -> int:
    # Wrong on purpose: the same search, but the numbers are placed in the order the ranges were given.
    n = len(start)
    low, high = 0, (max(start) + d - min(start)) // (n - 1)
    while low < high:
        gap = (low + high + 1) // 2
        previous, fits = start[0], True
        for s in start[1:]:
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
