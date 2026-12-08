def prime_palindrome(n: int) -> int:
    m = n
    while True:
        if is_prime(m) and str(m) == str(m)[::-1]:
            return m
        m += 1


def is_prime(x: int) -> bool:
    if x < 2:
        return False
    for d in range(2, x):
        if x % d == 0:
            return False
    return True
