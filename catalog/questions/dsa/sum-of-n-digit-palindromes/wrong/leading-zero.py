def sum_palindromes(n: int) -> str:
    # Wrong on purpose: the first digit may be 0, so numbers like 020 are counted.
    half = (n + 1) // 2
    per_digit = 10 ** (half - 1)
    total = 0
    for i in range(half):
        j = n - 1 - i
        weight = 10 ** j if i == j else 10 ** j + 10 ** i
        added = 45 * per_digit * weight
        total += added
    return str(total)
