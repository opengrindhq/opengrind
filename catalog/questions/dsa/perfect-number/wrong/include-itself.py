def check_perfect_number(num: int) -> bool:
    # Wrong on purpose: the total also counts num itself.
    total = 0
    d = 1
    while d * d <= num:
        if num % d == 0:
            total += d
            other = num // d
            if other != d:
                total += other
        d += 1
    return total == num
