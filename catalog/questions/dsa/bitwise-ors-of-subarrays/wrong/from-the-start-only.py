def subarray_bitwise_ors(arr):
    # Wrong on purpose: only the runs that begin at the first element are counted.
    seen = set()
    acc = 0
    for x in arr:
        acc |= x
        seen.add(acc)
    return len(seen)
