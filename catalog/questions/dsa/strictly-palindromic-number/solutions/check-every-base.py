def is_strictly_palindromic(n: int) -> bool:
    for base in range(2, n - 1):
        digits = []
        m = n
        while m:
            digits.append(m % base)
            m //= base
        if digits != digits[::-1]:
            return False
    return True
