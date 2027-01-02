def max_possible_score(start: list[int], d: int) -> int:
    points = sorted(start)
    n = len(points)
    widest = (points[-1] + d - points[0]) // (n - 1)  # an even share of the whole span
    best = 0
    for gap in range(widest + 1):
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
            best = gap  # wider than every gap that fit before it
    return best
