# Wrong on purpose: rejects every even number, including 2.
def is_prime(n: int) -> bool:
    if n < 2 or n % 2 == 0:
        return False
    i = 3
    while i * i <= n:
        if n % i == 0:
            return False
        i += 2
    return True
