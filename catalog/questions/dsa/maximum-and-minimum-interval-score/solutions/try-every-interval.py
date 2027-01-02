def max_min_interval_score(values: list[int]) -> list[int]:
    n = len(values)
    # The score only changes when an end passes a value, so the values are enough to try as ends.
    ends = sorted(set(values))
    # One more end past the largest value, so an interval can also hold nothing.
    ends.append(ends[-1] + 1)
    best, worst = -n, n
    for i in range(len(ends)):
        for j in range(i, len(ends)):
            x, y = ends[i], ends[j]
            inside = 0
            for value in values:
                if x <= value <= y:
                    inside += 1
            outside = n - inside
            score = inside - outside
            best = max(best, score)
            worst = min(worst, score)
    return [best, worst]
