def is_strictly_palindromic(n: int) -> bool:
    for base in range(2, n - 1):
        # The remainders are the digits of n in this base, last digit first.
        digits = []
        m = n
        while m:
            digit = m % base
            digits.append(digit)
            m //= base
        written = digits[::-1]
        if digits != written:
            return False
    return True
