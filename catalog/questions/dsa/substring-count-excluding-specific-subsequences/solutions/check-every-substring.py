def count_substrings(s: str, t: str) -> int:
    def has_subsequence(text, pattern):
        it = iter(text)
        return all(ch in it for ch in pattern)
    n = len(s)
    total = 0
    for l in range(n):
        for r in range(l, n):
            if not has_subsequence(s[l:r + 1], t):
                total += 1
    return total
