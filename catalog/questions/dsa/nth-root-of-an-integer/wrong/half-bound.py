def nth_root(n: int, m: int) -> int:
    # Wrong on purpose: search only up to half of m.
    low, high = 1, m // 2
    while low <= high:
        mid = (low + high) // 2
        power = mid ** n
        if power == m:
            return mid
        if power < m:
            low = mid + 1
        else:
            high = mid - 1
    return -1
