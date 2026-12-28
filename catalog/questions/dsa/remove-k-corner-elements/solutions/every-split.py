def max_remaining_sum(arr: list[int], k: int) -> int:
    n = len(arr)
    keep = n - k
    best = 0
    for from_front in range(k + 1):
        from_back = k - from_front
        first_back = from_front + keep  # the first element removed from the back
        total = 0
        for i in range(from_front, first_back):
            total += arr[i]
        best = max(best, total)
    return best
