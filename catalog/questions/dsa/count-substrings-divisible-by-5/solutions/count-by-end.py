def count_divisible_by_five(s: str) -> int:
    total = 0
    for end, digit in enumerate(s):
        starts = end + 1  # a substring ending here can start at 0, 1, ..., end
        if digit == '0' or digit == '5':
            total += starts
    return total
