def longest_palindrome_subseq(s: str) -> int:
    n = len(s)
    best = 0
    for mask in range(1 << n):
        chosen = [s[i] for i in range(n) if mask >> i & 1]
        if chosen == chosen[::-1] and len(chosen) > best:
            best = len(chosen)
    return best
