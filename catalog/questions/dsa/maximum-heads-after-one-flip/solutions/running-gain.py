def max_heads(arr: list[int]) -> int:
    heads = sum(arr)
    best = 0
    run = 0
    for x in arr:
        run = max(0, run + (-1 if x == 1 else 1))
        best = max(best, run)
    return heads + best
