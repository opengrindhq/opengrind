def max_selected_modules(capacities: list[int], thresholds: list[int]) -> int:
    # Wrong on purpose: the classic non-overlapping interval greedy, sorted by capacity.
    modules = sorted(zip(capacities, thresholds))
    count = 0
    last = -1
    for s, e in modules:
        if e >= last:
            count += 1
            last = s
    return count
