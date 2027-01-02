def swap_kth_from_ends(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: uses K itself as an index, but K counts from 1 and an index counts from 0.
    n = len(arr)
    start, end = k, n - 1 - k
    arr[start], arr[end] = arr[end], arr[start]
    return arr
