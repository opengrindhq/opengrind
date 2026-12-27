from math import perm


def num_dup_digits_at_most_n(n: int) -> int:
    digits = str(n)
    length = len(digits)
    # Shorter numbers: the first digit has 9 choices, then the rest come from the other 9 digits.
    shorter = 0
    for size in range(1, length):
        shorter += 9 * perm(9, size - 1)
    unique = shorter
    # Same length as n: keep the prefix that matches n, then pick a smaller digit at the next position.
    used = set()
    for i, ch in enumerate(digits):
        digit = int(ch)
        low = 1 if i == 0 else 0
        choices = 0
        for c in range(low, digit):
            if c not in used:
                choices += 1
        ways = perm(9 - i, length - i - 1)  # to fill every place after this one
        added = choices * ways
        unique += added
        if digit in used:
            break
        used.add(digit)
    else:
        unique += 1  # n itself has all different digits
    repeats = n - unique
    return repeats
