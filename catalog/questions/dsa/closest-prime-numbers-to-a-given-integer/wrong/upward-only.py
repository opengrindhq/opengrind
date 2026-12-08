def is_prime(x: int) -> bool:
    if x < 2:
        return False
    i = 2
    while i * i <= x:
        if x % i == 0:
            return False
        i += 1
    return True


def closest_primes(n: int) -> list[int]:
    # Wrong on purpose: only looks upward from n, so a closer prime below n is never seen.
    candidate = n
    while not is_prime(candidate):
        candidate += 1
    return [candidate]
