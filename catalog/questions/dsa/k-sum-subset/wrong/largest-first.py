def max_subset_sum(arr: list[int], k: int) -> int:
    # Wrong on purpose: take the largest numbers that still fit.
    total = 0
    for x in sorted(arr, reverse=True):
        if total + x <= k:
            total += x
    return total
