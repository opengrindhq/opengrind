def nth_root(n: int, m: int) -> int:
    low, high = 1, m
    while low <= high:
        mid = (low + high) // 2
        power = 1
        for times in range(1, n + 1):
            power *= mid
            if power > m:
                break  # already too big, and more multiplying can't bring it back
        if power == m:
            return mid
        if power < m:
            low = mid + 1  # mid is too small, so every smaller guess is too
        else:
            high = mid - 1  # mid is too big, so every bigger guess is too
    return -1
