def max_heads(arr: list[int]) -> int:
    # Wrong on purpose: only tries runs that start at the first coin.
    heads = sum(arr)
    gain = 0
    best = 0
    for x in arr:
        score = -1 if x == 1 else 1
        gain += score
        best = max(best, gain)
    return heads + best
