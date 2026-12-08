def min_swaps_to_group(data: list[int]) -> int:
    # Count the 1s inside every placement of the block from scratch.
    t = sum(data)
    best = t
    for start in range(len(data) - t + 1):
        ones = 0
        for i in range(start, start + t):
            ones += data[i]
        best = min(best, t - ones)
    return best
