def min_special_sum(arr: list[int]) -> int:
    n = len(arr)
    best = None
    for i in range(n):
        first = 0
        for j in range(i + 1):
            first += arr[j]
        second = 0
        # Starts at i, not i + 1: arr[i] is in both parts.
        for j in range(i, n):
            second += arr[j]
        special = first + second
        if best is None or special < best:
            best = special
    return best
