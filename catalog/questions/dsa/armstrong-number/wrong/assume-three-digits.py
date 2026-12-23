def is_armstrong(num: int) -> bool:
    # Wrong on purpose: always cubes the digits, as in the common three-digit example.
    digits = str(num)
    exponent = 3
    total = 0
    for d in digits:
        digit = int(d)
        power = digit ** exponent
        total += power
    return total == num
