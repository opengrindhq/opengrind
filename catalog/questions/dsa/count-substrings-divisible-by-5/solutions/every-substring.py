def count_divisible_by_five(s: str) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        rest = 0
        for end in range(start, n):
            digit = int(s[end])
            value = rest * 10 + digit  # same remainder as the whole substring
            rest = value % 5
            if rest == 0:
                total += 1
    return total
