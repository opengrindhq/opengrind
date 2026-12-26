def min_days(n: int) -> int:
    # Wrong on purpose: always take the biggest bite there is, two thirds, then a half, then one orange.
    days = 0
    while n > 0:
        if n % 3 == 0:
            eaten = n // 3 * 2
        elif n % 2 == 0:
            eaten = n // 2
        else:
            eaten = 1
        n -= eaten
        days += 1
    return days
