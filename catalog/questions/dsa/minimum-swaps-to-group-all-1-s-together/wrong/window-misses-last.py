def min_swaps_to_group(data: list[int]) -> int:
    # Wrong on purpose: the placement that ends at the last position is never checked.
    t = sum(data)
    best = t
    for start in range(len(data) - t):
        ones = sum(data[start:start + t])
        best = min(best, t - ones)
    return best
