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
    # Wrong on purpose: keeps a copy of every prime substring, so repeats are counted again.
    primes = []
    n = len(s)
    for i in range(n):
        for j in range(i + 1, n + 1):
            value = int(s[i:j])
            if is_prime(value):
                primes.append(value)
    top = sorted(primes, reverse=True)[:3]
    return sum(top)
