def max_possible_score(start: list[int], d: int) -> int:
    points = sorted(start)
    n = len(points)
    low, high = 0, (points[-1] + d - points[0]) // (n - 1)
    while low < high:
        gap = (low + high + 1) // 2  # round up, so moving low onto gap always shrinks the range
        picks = [points[0]]
        for i in range(1, n):
            last = picks[-1]
            least = last + gap  # anything lower is too close to the last pick
            end = points[i] + d
            pick = max(points[i], least)
            if pick > end:
                break
            picks.append(pick)
        if len(picks) == n:
            low = gap  # the same picks suit every narrower gap; this one may still be the widest
        else:
            high = gap - 1  # too wide, so every wider gap is too
    return low
