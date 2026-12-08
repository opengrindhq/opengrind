# Wrong on purpose: stops one short of the root, so perfect squares slip through.
def is_prime(n: int) -> bool:
    if n < 2:
        return False
    i = 2
    while i * i < n:
        if n % i == 0:
            return False
        i += 1
    return True
