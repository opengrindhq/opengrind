def count_house_placements(n):
    mod = 10**9 + 7
    # The counts for one side with 0 plots and with 1 plot: no plots is one pattern, one plot is empty or a house.
    prev, cur = 1, 2
    for plots in range(2, n + 1):
        total = (cur + prev) % mod  # the new plot is empty, or has a house
        prev = cur
        cur = total
    return cur * cur % mod
