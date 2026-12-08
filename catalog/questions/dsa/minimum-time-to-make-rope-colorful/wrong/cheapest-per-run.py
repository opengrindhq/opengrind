def min_cost(colors, needed_time):
    # Wrong on purpose: removes only the cheapest balloon of each run.
    n = len(colors)
    total = 0
    i = 0
    while i < n:
        j = i
        cheapest = needed_time[i]
        while j < n and colors[j] == colors[i]:
            cheapest = min(cheapest, needed_time[j])
            j += 1
        total += cheapest if j - i > 1 else 0
        i = j
    return total
