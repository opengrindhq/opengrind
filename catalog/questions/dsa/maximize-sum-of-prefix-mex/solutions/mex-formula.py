def max_prefix_mex_sum(arr: list[int]) -> int:
    present = set(arr)
    k = 0
    while k in present:
        k += 1
    # Each slot earns at most min(position, k); placing 0, 1, ..., k-1 in order reaches that cap.
    n = len(arr)
    return k * (k + 1) // 2 + (n - k) * k
