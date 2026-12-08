def count_substrings(s: str) -> int:
    # Wrong on purpose: counts each distinct palindrome once, however many places it appears.
    found = set()
    n = len(s)
    for i in range(n):
        for j in range(i + 1, n + 1):
            piece = s[i:j]
            if piece == piece[::-1]:
                found.add(piece)
    return len(found)
