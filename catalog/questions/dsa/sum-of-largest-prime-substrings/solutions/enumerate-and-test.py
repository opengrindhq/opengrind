def is_prime(value: int) -> bool:
    if value < 2:
        return False
    d = 2
    while d * d <= value:
        if value % d == 0:
            return False
        d += 1
    return True


def sum_largest_primes(s: str) -> int:
    found = set()
    n = len(s)
    for start in range(n):
        value = 0
        for end in range(start, n):
            digit = int(s[end])
            value = value * 10 + digit
            if value not in found and is_prime(value):
                found.add(value)
    top = sorted(found, reverse=True)[:3]
    return sum(top)
