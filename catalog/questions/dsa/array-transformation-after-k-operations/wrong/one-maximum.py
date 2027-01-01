def transform_after_k(arr, k):
    # Wrong on purpose: looks up the largest once. Two rounds with the same largest cancel,
    # so k % 2 rounds are enough to show what it returns.
    mx = max(arr)
    values = list(arr)
    for _ in range(k % 2):
        values = [mx - x for x in values]
    return values
