def max_heads(arr: list[int]) -> int:
    heads = sum(arr)
    best = 0
    n = len(arr)
    for start in range(n):
        gain = 0
        start_best = 0  # the best gain from this start, or 0 for flipping nothing
        for end in range(start, n):
            score = -1 if arr[end] == 1 else 1
            gain += score
            start_best = max(start_best, gain)
            best = max(best, gain)
    return heads + best
