def consecutive_numbers_sum(n: int) -> int:
    # Wrong on purpose: counts every divisor, including the even ones.
    count = 0
    d = 1
    while d * d <= n:
        if n % d == 0:
            count += 1 if d * d == n else 2
        d += 1
    return count
