from math import perm


def num_dup_digits_at_most_n(n: int) -> int:
    digits = str(n)
    length = len(digits)
    unique = 0
    # Shorter numbers: the first digit has 9 choices, then the rest come from the other 9 digits.
    for size in range(1, length):
        unique += 9 * perm(9, size - 1)
    # Same length as n: keep the prefix that matches n, then pick a smaller digit at the next position.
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
    else:
        unique += 1  # n itself has all different digits
    return n - unique
