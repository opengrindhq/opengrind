def max_heads(arr: list[int]) -> int:
    # Wrong on purpose: only flips that start at the first coin.
    heads = sum(arr)
    gain = 0
    best = 0
    for x in arr:
        gain += 1 if x == 0 else -1
        best = max(best, gain)
    return heads + best
