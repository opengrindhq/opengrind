from math import gcd


def totient(n: int) -> int:
    count = 0
    for k in range(1, n + 1):
        shared = gcd(k, n)  # the largest number that divides both
        if shared == 1:
            count += 1
    return count
