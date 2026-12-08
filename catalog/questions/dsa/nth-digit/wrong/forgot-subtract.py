def find_nth_digit(n: int) -> int:
    # Wrong on purpose: finds the right group but never subtracts the digits of the groups it skipped.
    digits, count, start = 1, 9, 1
    while n > digits * count:
        digits += 1
        count *= 10
        start *= 10
    number = start + (n - 1) // digits
    return int(str(number)[(n - 1) % digits])
