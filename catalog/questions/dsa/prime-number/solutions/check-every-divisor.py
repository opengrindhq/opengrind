def is_prime(n: int) -> bool:
    if n < 2:
        return False
    for d in range(2, n):
        remainder = n % d
        if remainder == 0:
            return False
    return True
