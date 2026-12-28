from math import gcd


def simplified_fractions(n):
    result = []
    for denominator in range(2, n + 1):
        for numerator in range(1, denominator):
            shared = gcd(numerator, denominator)
            if shared == 1:
                result.append(f"{numerator}/{denominator}")
    return result
