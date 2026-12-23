def min_days(bloom_day: list[int], m: int, k: int) -> int:
    if m * k > len(bloom_day):
        return -1

    def count_bouquets(day: int) -> int:
        bouquets = 0
        run = 0
        for bloom in bloom_day:
            run = run + 1 if bloom <= day else 0
            if run == k:
                bouquets += 1
                run = 0
                if bouquets == m:
                    break  # enough: no need to read the rest of the row
        return bouquets

    low, high = min(bloom_day), max(bloom_day)
    while low < high:
        mid = (low + high) // 2
        bouquets = count_bouquets(mid)
        if bouquets == m:
            high = mid  # every later day has enough too; mid may still be the earliest
        else:
            low = mid + 1  # mid is too early, so every earlier day is too
    return low
