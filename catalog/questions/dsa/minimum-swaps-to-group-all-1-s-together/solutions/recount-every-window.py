def min_swaps_to_group(data: list[int]) -> int:
    # Count the 1s inside every placement of the block from scratch.
    t = sum(data)
    best = t
    for start in range(len(data) - t + 1):
        end = start + t - 1
        ones = 0
        for i in range(start, end + 1):
            ones += data[i]
        swaps = t - ones
        best = min(best, swaps)
    return best
