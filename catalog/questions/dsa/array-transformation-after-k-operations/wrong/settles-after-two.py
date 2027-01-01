def transform_after_k(arr, k):
    # Wrong on purpose: stops after two rounds, as if the list no longer changed.
    values = list(arr)
    for _ in range(min(k, 2)):
        mx = max(values)
        values = [mx - x for x in values]
    return values
