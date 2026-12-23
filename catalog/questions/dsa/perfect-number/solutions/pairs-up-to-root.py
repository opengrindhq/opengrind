def check_perfect_number(num: int) -> bool:
    if num < 2:
        return False
    total = 1
    d = 2
    while d * d <= num:
        remainder = num % d
        other = num // d
        if remainder == 0:
            total += d
            if other != d:
                total += other
        d += 1
    return total == num
