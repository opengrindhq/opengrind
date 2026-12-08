def min_cost(colors, needed_time):
    # Wrong on purpose: removes the later balloon of every matching pair, whatever it costs.
    total = 0
    for i in range(1, len(colors)):
        if colors[i] == colors[i - 1]:
            total += needed_time[i]
    return total
