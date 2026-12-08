def find_nth_digit(n: int) -> int:
    # Wrong on purpose: the one-digit group is given ten numbers, counting zero as one of them.
    digits, count, start = 1, 10, 1
    while n > digits * count:
        n -= digits * count
        digits += 1
        count *= 10
        start *= 10
    number = start + (n - 1) // digits
    return int(str(number)[(n - 1) % digits])
