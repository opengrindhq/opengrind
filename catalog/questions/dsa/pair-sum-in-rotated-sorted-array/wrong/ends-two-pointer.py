def has_pair_with_sum(arr: list[int], k: int) -> bool:
    # Wrong on purpose: walk inward from both ends, as if the array were still sorted.
    lo, hi = 0, len(arr) - 1
    while lo < hi:
        low, high = arr[lo], arr[hi]
        total = low + high
        if total == k:
            return True
        if total < k:
            lo += 1
        else:
            hi -= 1
    return False
