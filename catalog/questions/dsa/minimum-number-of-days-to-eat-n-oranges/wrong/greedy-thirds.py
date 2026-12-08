def min_days(n: int) -> int:
    # Wrong on purpose: always take the biggest bite there is, a third, then a half, then one orange.
    days = 0
    while n > 0:
        if n % 3 == 0:
            n = n // 3
        elif n % 2 == 0:
            n = n // 2
        else:
            n -= 1
        days += 1
    return days
