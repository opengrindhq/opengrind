def min_swaps_to_group(data: list[int]) -> int:
    # Every placement of the block is a window as long as the number of 1s. Each swap moves one 1
    # into the block in exchange for one 0 out of it, so a window costs its count of 0s.
    t = sum(data)
    ones = sum(data[:t])
    best = t - ones
    for i in range(t, len(data)):
        ones += data[i] - data[i - t]
        best = min(best, t - ones)
    return best
