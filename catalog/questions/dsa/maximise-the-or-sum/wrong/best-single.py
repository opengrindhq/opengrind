def max_or_sum(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: only the largest single value from each array counts.
    return max(arr1) + max(arr2)
