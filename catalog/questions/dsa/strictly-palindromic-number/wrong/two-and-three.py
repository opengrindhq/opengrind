def is_strictly_palindromic(n: int) -> bool:
    # Wrong on purpose: only bases 2 and 3 are checked.
    def reads_same(base: int) -> bool:
        digits = []
        m = n
        while m:
            digits.append(m % base)
            m //= base
        return digits == digits[::-1]

    return reads_same(2) and reads_same(3)
