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
        return bouquets

    day = min(bloom_day)
    while True:
        bouquets = count_bouquets(day)
        if bouquets >= m:
            return day
        day += 1  # by the last bloom day the whole row is in bloom, which is always enough
