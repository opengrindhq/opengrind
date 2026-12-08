def add_digits(num: int) -> int:
    while num >= 10:
        rest, total = num, 0
        while rest:
            rest, digit = divmod(rest, 10)
            total += digit
        num = total
    return num
