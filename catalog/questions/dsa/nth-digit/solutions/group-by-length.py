def find_nth_digit(n: int) -> int:
    # Numbers with d digits: 9 * 10^(d - 1) of them, and each adds d digits to the stream.
    digits, count, start = 1, 9, 1
    while n > digits * count:
        n -= digits * count
        digits += 1
        count *= 10
        start *= 10
    number = start + (n - 1) // digits
    return int(str(number)[(n - 1) % digits])
