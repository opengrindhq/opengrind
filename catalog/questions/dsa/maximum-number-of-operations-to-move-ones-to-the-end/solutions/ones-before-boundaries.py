def max_operations(s: str) -> int:
    ones_so_far = 0
    total = 0
    for i, ch in enumerate(s):
        if ch == "1":
            ones_so_far += 1
        elif i > 0 and s[i - 1] == "1":
            total += ones_so_far
    return total
