def reordered_power_of2(n):
    wanted = digit_counts(n)
    for exponent in range(40):
        power = 1 << exponent
        counts = digit_counts(power)
        if counts == wanted:
            return True
    return False


def digit_counts(value):
    counts = [0] * 10
    while value > 0:
        digit = value % 10
        counts[digit] += 1
        value //= 10
    return counts
