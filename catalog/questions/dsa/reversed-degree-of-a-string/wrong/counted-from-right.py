def reverse_degree(s: str) -> int:
    # Wrong on purpose: positions are counted from the right end of the string.
    total = 0
    n = len(s)
    for i, c in enumerate(s):
        total += (27 - (ord(c) - ord('a') + 1)) * (n - i)
    return total
