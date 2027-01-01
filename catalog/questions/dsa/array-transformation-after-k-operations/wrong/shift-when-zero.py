def transform_after_k(arr, k):
    # Wrong on purpose: treats K = 0 like every other even K.
    if k % 2 == 1:
        mx = max(arr)
        return [mx - x for x in arr]
    mn = min(arr)
    return [x - mn for x in arr]
