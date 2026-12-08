def prime_palindrome(n: int) -> int:
    # Wrong on purpose: jumps past every even digit count, so 11 is never found.
    digits = len(str(n))
    if digits % 2 == 0:
        digits += 1
    while True:
        half = (digits + 1) // 2
        for root in range(10 ** (half - 1), 10 ** half):
            text = str(root)
            candidate = int(text + text[-2::-1])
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
