def min_cost(colors: str, needed_time: list[int]) -> int:
    n = len(colors)
    total = 0
    i = 0  # where the current run starts
    while i < n:
        color = colors[i]
        keep = i  # the costliest balloon of this run so far
        run_sum = 0
        j = i
        while j < n and colors[j] == color:
            run_sum += needed_time[j]
            if needed_time[j] > needed_time[keep]:
                keep = j
            j += 1
        # One balloon of the run stays. All the others come off.
        run_max = needed_time[keep]
        run_cost = run_sum - run_max
        total += run_cost
        i = j
    return total
