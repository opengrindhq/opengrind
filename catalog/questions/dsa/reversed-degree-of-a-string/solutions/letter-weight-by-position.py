def reverse_degree(s: str) -> int:
    total = 0
    for i, c in enumerate(s, start=1):
        weight = 27 - (ord(c) - ord('a') + 1)
        total += weight * i
    return total
