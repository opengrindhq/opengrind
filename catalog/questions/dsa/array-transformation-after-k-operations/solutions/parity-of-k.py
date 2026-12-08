def transform_after_k(arr, k):
    if k == 0:
        return list(arr)
    if k % 2 == 1:
        mx = max(arr)
        return [mx - x for x in arr]
    mn = min(arr)
    return [x - mn for x in arr]
