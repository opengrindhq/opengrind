def has_pair_with_sum(arr: list[int], k: int) -> bool:
    n = len(arr)
    # Reading arr from its smallest element gives the sorted order; index it with modulo.
    p = arr.index(min(arr))
    lo, hi = 0, n - 1
    while lo < hi:
        s = arr[(p + lo) % n] + arr[(p + hi) % n]
        if s == k:
            return True
        if s < k:
            lo += 1
        else:
            hi -= 1
    return False
