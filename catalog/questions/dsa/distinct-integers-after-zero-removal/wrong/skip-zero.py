def distinct_after_zero_removal(n: int) -> int:
    # Wrong on purpose: when n has a zero, it skips that place and carries on.
    digits = str(n)
    k = len(digits)
    total = sum(9 ** d for d in range(1, k))
    for i, ch in enumerate(digits):
        c = int(ch)
        if c == 0:
            continue
        total += (c - 1) * 9 ** (k - i - 1)
    return total + 1
