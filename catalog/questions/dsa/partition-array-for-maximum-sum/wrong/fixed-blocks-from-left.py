def max_sum_after_partitioning(arr: list[int], k: int) -> int:
    # Wrong on purpose: cuts full blocks of k from the left, so a shorter piece is never tried in the middle.
    total = 0
    start = 0
    while start < len(arr):
        block = arr[start:start + k]
        total += max(block) * len(block)
        start += k
    return total
