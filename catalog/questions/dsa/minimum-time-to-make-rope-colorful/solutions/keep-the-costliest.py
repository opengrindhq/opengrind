def min_cost(colors, needed_time):
    n = len(colors)
    total = 0
    i = 0
    while i < n:
        j = i
        run_sum = 0
        run_max = 0
        while j < n and colors[j] == colors[i]:
            run_sum += needed_time[j]
            run_max = max(run_max, needed_time[j])
            j += 1
        total += run_sum - run_max
        i = j
    return total
