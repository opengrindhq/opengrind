def has_pair_with_sum(arr: list[int], k: int) -> bool:
    n = len(arr)
    # Read from the smallest value, wrapping past the end, and arr is in sorted order.
    start = 0
    for i in range(1, n):
        if arr[i] < arr[start]:
            start = i
    # lo and hi count steps from start; the modulo turns them into positions in arr.
    lo, hi = 0, n - 1
    while lo < hi:
        low_pos = (start + lo) % n
        high_pos = (start + hi) % n
        low, high = arr[low_pos], arr[high_pos]
        total = low + high
        if total == k:
            return True
        if total < k:
            lo += 1
        else:
            hi -= 1
    return False
