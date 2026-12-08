def max_revenue(vacant_seats: list[int], fans: int) -> int:
    # Wrong on purpose: sell each row out completely, fullest row first, before moving on.
    total = 0
    for seats in sorted(vacant_seats, reverse=True):
        k = seats
        while k > 0 and fans > 0:
            total += k
            k -= 1
            fans -= 1
    return total
