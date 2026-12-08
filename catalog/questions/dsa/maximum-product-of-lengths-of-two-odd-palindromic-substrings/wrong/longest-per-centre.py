def max_product(s: str) -> int:
    # Wrong on purpose: each centre contributes only its longest odd palindrome, never a shorter one inside it.
    n = len(s)
    spans = []
    for c in range(n):
        r = 0
        while c - r - 1 >= 0 and c + r + 1 < n and s[c - r - 1] == s[c + r + 1]:
            r += 1
        spans.append((c - r, c + r, 2 * r + 1))
    best = 0
    for j in range(n - 1):
        left = max([length for lo, hi, length in spans if hi <= j], default=0)
        right = max([length for lo, hi, length in spans if lo >= j + 1], default=0)
        best = max(best, left * right)
    return best
