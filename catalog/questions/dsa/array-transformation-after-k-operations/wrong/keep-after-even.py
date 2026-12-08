def transform_after_k(arr, k):
    # Wrong on purpose: treats an even number of operations as undoing them all.
    if k % 2 == 1:
        mx = max(arr)
        return [mx - x for x in arr]
    return list(arr)
