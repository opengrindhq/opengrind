def min_swaps_to_group(data: list[int]) -> int:
    # The block is as long as the number of 1s. Each swap brings one 1 into it and sends one 0 out,
    # so a placement costs its count of 0s.
    t = sum(data)
    ones = 0
    for i in range(t):
        ones += data[i]
    best = t - ones
    for end in range(t, len(data)):
        start = end - t + 1
        entering = data[end]
        leaving = data[start - 1]
        ones += entering - leaving
        swaps = t - ones
        best = min(best, swaps)
    return best
