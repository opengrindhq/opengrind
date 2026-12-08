from collections import Counter


def reordered_power_of2(n):
    wanted = Counter(str(n))
    for exponent in range(40):
        if Counter(str(1 << exponent)) == wanted:
            return True
    return False
