def count_special_palindromes(s: str) -> int:
    n = len(s)
    total = 0
    for start in range(n - 1):
        for end in range(start + 1, n):
            # Every letter must match the first one, except a letter at the exact middle.
            pos = start
            while pos <= end and (s[pos] == s[start] or pos - start == end - pos):
                pos += 1
            if pos > end:
                total += 1
    return total
