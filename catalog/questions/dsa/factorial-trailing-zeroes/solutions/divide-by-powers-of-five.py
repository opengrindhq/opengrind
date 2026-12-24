def trailing_zeroes(n: int) -> int:
    total = 0
    power = 5
    while power <= n:
        count = n // power  # how many numbers up to n are multiples of power
        total += count
        power *= 5
    return total
