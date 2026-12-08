def is_prime(n: int) -> bool:
    if n < 2:
        return False
    i = 2
    while i * i <= n:
        if n % i == 0:
            return False
        i += 1
    return True


def sum_largest_primes(s: str) -> int:
    found = set()
    n = len(s)
    for i in range(n):
        for j in range(i + 1, n + 1):
            value = int(s[i:j])
            if value not in found and is_prime(value):
                found.add(value)
    top = sorted(found, reverse=True)[:3]
    return sum(top)
