def sum_max_min(arr: list[int]) -> int:
    # Wrong on purpose: the least is searched from the second element onward only.
    lo = min(arr[1:]) if len(arr) > 1 else arr[0]
    return max(arr) + lo
