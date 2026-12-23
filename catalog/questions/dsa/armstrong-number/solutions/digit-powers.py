def is_armstrong(num: int) -> bool:
    digits = str(num)
    k = len(digits)  # the exponent, the same for every digit
    total = 0
    for d in digits:
        digit = int(d)
        power = digit ** k
        total += power
    return total == num
