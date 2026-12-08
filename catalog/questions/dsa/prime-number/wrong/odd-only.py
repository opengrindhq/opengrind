# Wrong on purpose: treats every odd number as prime.
def is_prime(n: int) -> bool:
    return n == 2 or (n > 1 and n % 2 == 1)
