def count_house_placements(n):
    mod = 10**9 + 7
    # prev and cur are the counts for one side of 0 and 1 plots: nothing fits on zero plots, and one plot is empty or a house.
    prev, cur = 1, 2
    for _ in range(n - 1):
        prev, cur = cur, (prev + cur) % mod
    return cur * cur % mod
