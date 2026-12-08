def min_days(bloom_day: list[int], m: int, k: int) -> int:
    # Wrong on purpose: counts one bouquet for each run of bushes in bloom, however long the run is.
    if m * k > len(bloom_day):
        return -1

    def can_make(day: int) -> bool:
        bouquets = 0
        run = 0
        for bloom in bloom_day:
            if bloom <= day:
                run += 1
            else:
                if run >= k:
                    bouquets += 1
                run = 0
        if run >= k:
            bouquets += 1
        return bouquets >= m

    low, high = min(bloom_day), max(bloom_day)
    while low < high:
        mid = (low + high) // 2
        if can_make(mid):
            high = mid
        else:
            low = mid + 1
    return low
