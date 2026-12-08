def peak_index_in_mountain_array(arr: list[int]) -> int:
    # Wrong on purpose: assumes the peak lies in the middle half of the list and searches only there.
    n = len(arr)
    return max(range(n // 4, n - n // 4), key=lambda i: arr[i])
