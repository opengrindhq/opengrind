def swap_kth_from_ends(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: treats K as a zero-based index.
    n = len(arr)
    arr[k], arr[n - 1 - k] = arr[n - 1 - k], arr[k]
    return arr
