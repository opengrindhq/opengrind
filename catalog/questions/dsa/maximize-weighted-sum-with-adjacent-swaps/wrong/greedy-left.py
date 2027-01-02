def max_weighted_sum(arr: list[int]) -> int:
    # Wrong on purpose: swap every descending pair met from the left, then skip both indices.
    total = 0
    for i, v in enumerate(arr):
        total += v * (i + 1)
    i = 0
    n = len(arr)
    while i + 1 < n:
        change = arr[i] - arr[i + 1]
        if change > 0:
            total += change
            i += 2
        else:
            i += 1
    return total
