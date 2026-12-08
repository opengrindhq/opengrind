def check_perfect_number(num: int) -> bool:
    # Wrong on purpose: adds the small divisor of each pair and forgets the large one.
    if num < 2:
        return False
    total = 1
    d = 2
    while d * d <= num:
        if num % d == 0:
            total += d
        d += 1
    return total == num
