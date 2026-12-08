def sum_palindromes(n: int) -> str:
    half = (n + 1) // 2
    lowest = 0 if n == 1 else 1
    combos = (10 - lowest) * 10 ** (half - 1)
    total = 0
    for i in range(half):
        per_digit = combos // (10 - lowest) if i == 0 else combos // 10
        j = n - 1 - i
        weight = 10 ** j if i == j else 10 ** j + 10 ** i
        total += 45 * per_digit * weight
    return str(total)
