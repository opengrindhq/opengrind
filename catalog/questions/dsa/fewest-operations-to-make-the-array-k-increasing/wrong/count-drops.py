def k_increasing(arr: list[int], k: int) -> int:
    # Wrong on purpose: counts each position smaller than the one k before it as one change.
    return sum(1 for i in range(k, len(arr)) if arr[i - k] > arr[i])
