def intersection_size_two(intervals: list[list[int]]) -> int:
    # Wrong on purpose: handles the intervals in order of start, so a long early interval takes numbers
    # that a short one inside it could have shared.
    chosen: list[int] = []
    for start, end in sorted(intervals):
        inside = [v for v in chosen if start <= v <= end]
        need = 2 - len(inside)
        if need == 2:
            chosen += [end - 1, end]
        elif need == 1:
            chosen.append(end)
        chosen.sort()
    return len(chosen)
