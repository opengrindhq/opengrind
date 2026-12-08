from collections import Counter


def reordered_power_of2(n):
    # Wrong on purpose: only powers of two no bigger than n are tried.
    wanted = Counter(str(n))
    power = 1
    while power <= n:
        if Counter(str(power)) == wanted:
            return True
        power *= 2
    return False
