def swap_kth_from_ends(arr: list[int], k: int) -> list[int]:
    n = len(arr)
    start, end = k - 1, n - k
    arr[start], arr[end] = arr[end], arr[start]
    return arr
