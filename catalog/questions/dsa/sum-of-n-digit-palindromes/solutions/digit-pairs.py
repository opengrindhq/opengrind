def sum_palindromes(n: int) -> str:
    half = (n + 1) // 2
    lowest = 0 if n == 1 else 1
    combos = (10 - lowest) * 10 ** (half - 1)
    total = 0
    for i in range(half):
        per_digit = combos // (10 - lowest) if i == 0 else combos // 10
        digit_total = 45 * per_digit  # 0 + 1 + ... + 9 = 45
        j = n - 1 - i
        left_place, right_place = 10 ** j, 10 ** i
        weight = left_place if i == j else left_place + right_place
        added = digit_total * weight
        total += added
    return str(total)
