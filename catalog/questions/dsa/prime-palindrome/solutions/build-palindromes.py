def prime_palindrome(n: int) -> int:
    # A palindrome with an even number of digits is a multiple of 11, so 11 is the only prime one.
    for prime in (2, 3, 5, 7, 11):
        if prime >= n:
            return prime
    digits = len(str(n))
    if digits % 2 == 0:
        digits += 1
    while True:
        size = (digits + 1) // 2
        for half in range(10 ** (size - 1), 10 ** size):
            text = str(half)
            mirror = text[-2::-1]
            candidate = int(text + mirror)
            if candidate >= n and is_prime(candidate):
                return candidate
        digits += 2


def is_prime(x: int) -> bool:
    if x < 2 or x % 2 == 0:
        return x == 2
    d = 3
    while d * d <= x:
        if x % d == 0:
            return False
        d += 2
    return True
