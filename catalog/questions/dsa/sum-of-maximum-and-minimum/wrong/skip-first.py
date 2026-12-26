def sum_max_min(arr: list[int]) -> int:
    # Wrong on purpose: the smallest is searched from the second number onward only.
    lo = min(arr[1:]) if len(arr) > 1 else arr[0]
    return max(arr) + lo
