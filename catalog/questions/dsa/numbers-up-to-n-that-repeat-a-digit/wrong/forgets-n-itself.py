from math import perm


def num_dup_digits_at_most_n(n: int) -> int:
    # Wrong on purpose: counts the all-different numbers below n and never checks n itself.
    digits = str(n)
    length = len(digits)
    unique = 0
    for size in range(1, length):
        unique += 9 * perm(9, size - 1)
    used = set()
    for i, ch in enumerate(digits):
        digit = int(ch)
        low = 1 if i == 0 else 0
        for c in range(low, digit):
            if c not in used:
                unique += perm(9 - i, length - i - 1)
        if digit in used:
            break
        used.add(digit)
    return n - unique
