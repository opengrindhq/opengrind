def distinct_after_zero_removal(n: int) -> int:
    digits = str(n)
    k = len(digits)
    total = sum(9 ** d for d in range(1, k))
    for i, ch in enumerate(digits):
        c = int(ch)
        if c == 0:
            return total
        total += (c - 1) * 9 ** (k - i - 1)
    return total + 1
