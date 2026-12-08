def count_divisible_by_five(s: str) -> int:
    total = 0
    for j, ch in enumerate(s):
        if ch == '0' or ch == '5':
            total += j + 1
    return total
