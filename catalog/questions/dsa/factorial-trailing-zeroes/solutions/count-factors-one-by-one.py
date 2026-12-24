def trailing_zeroes(n: int) -> int:
    total = 0
    for number in range(1, n + 1):
        rest = number
        while rest % 5 == 0:  # a number like 25 holds more than one 5
            total += 1
            rest //= 5
    return total
