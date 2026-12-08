def is_prime(d: int) -> bool:
    if d < 2:
        return False
    k = 2
    while k * k <= d:
        if d % k == 0:
            return False
        k += 1
    return True


def largest_prime_factor(n: int) -> int:
    for d in range(n, 1, -1):
        if n % d == 0 and is_prime(d):
            return d
    return -1
