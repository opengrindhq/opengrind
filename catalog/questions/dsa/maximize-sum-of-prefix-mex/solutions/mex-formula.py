def max_prefix_mex_sum(arr: list[int]) -> int:
    present = set(arr)
    k = 0
    while k in present:
        k += 1
    n = len(arr)
    climb = k * (k + 1) // 2  # slots 1 to k earn 1, 2, ..., k
    flat = (n - k) * k  # every later slot earns k
    return climb + flat
