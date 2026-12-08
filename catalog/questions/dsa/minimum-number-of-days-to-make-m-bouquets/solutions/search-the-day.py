def min_days(bloom_day: list[int], m: int, k: int) -> int:
    if m * k > len(bloom_day):
        return -1

    def can_make(day: int) -> bool:
        bouquets = 0
        run = 0
        for bloom in bloom_day:
            run = run + 1 if bloom <= day else 0
            if run == k:
                bouquets += 1
                run = 0
                if bouquets == m:
                    return True
        return False

    low, high = min(bloom_day), max(bloom_day)
    while low < high:
        mid = (low + high) // 2
        if can_make(mid):
            high = mid
        else:
            low = mid + 1
    return low
