def find_subarray(arr: list[int]) -> list[int]:
    n = len(arr)
    lo = 0  # earlier position with the smallest value minus position
    hi = 0  # earlier position with the largest value plus position
    for j in range(1, n):
        # arr[j] - arr[i] > j - i + 1 is the same as (arr[j] - j) - (arr[i] - i) >= 2.
        if arr[j] - j - (arr[lo] - lo) >= 2:
            return [lo + 1, j + 1]
        if arr[hi] + hi - (arr[j] + j) >= 2:
            return [hi + 1, j + 1]
        if arr[j] - j < arr[lo] - lo:
            lo = j
        if arr[j] + j > arr[hi] + hi:
            hi = j
    return [-1, -1]
