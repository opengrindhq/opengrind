def abbreviate_product(left, right):
    twos = fives = 0
    mantissa, power = 1.0, 0
    for k in range(left, right + 1):
        x = k
        while x % 2 == 0:
            x //= 2
            twos += 1
        while x % 5 == 0:
            x //= 5
            fives += 1
        mantissa *= k
        while mantissa >= 10.0:
            mantissa /= 10.0
            power += 1
    zeros = min(twos, fives)
    digits = power + 1 - zeros
    if digits <= 10:
        rest = 1
        for k in range(left, right + 1):
            x = k
            while x % 2 == 0:
                x //= 2
            while x % 5 == 0:
                x //= 5
            rest *= x
        rest *= 2 ** (twos - zeros) * 5 ** (fives - zeros)
        return f"{rest}e{zeros}"
    first_five = str(int(mantissa * 10000 + 1e-6))
    tail = 1
    for k in range(left, right + 1):
        x = k
        while x % 2 == 0:
            x //= 2
        while x % 5 == 0:
            x //= 5
        tail = tail * x % 100000
    tail = tail * pow(2, twos - zeros, 100000) * pow(5, fives - zeros, 100000) % 100000
    last_five = f"{tail:05d}"
    return f"{first_five}...{last_five}e{zeros}"
