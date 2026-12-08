def nth_root(n: int, m: int) -> int:
    low, high = 1, m
    while low <= high:
        mid = (low + high) // 2
        power = 1
        for _ in range(n):
            power *= mid
            if power > m:
                break
        if power == m:
            return mid
        if power < m:
            low = mid + 1
        else:
            high = mid - 1
    return -1
