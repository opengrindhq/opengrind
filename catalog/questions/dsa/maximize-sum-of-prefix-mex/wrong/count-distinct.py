def max_prefix_mex_sum(arr: list[int]) -> int:
    # Wrong on purpose: counts the different values instead of finding the first one missing.
    k = len(set(arr))
    n = len(arr)
    return k * (k + 1) // 2 + (n - k) * k
