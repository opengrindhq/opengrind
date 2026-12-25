def max_heads(arr: list[int]) -> int:
    heads = sum(arr)
    best = 0  # flipping nothing gains 0
    gain = 0  # the gain of the open run, which ends at this coin
    for x in arr:
        score = -1 if x == 1 else 1
        extended = gain + score
        gain = max(0, extended)  # below zero: drop the run
        best = max(best, gain)
    return heads + best
