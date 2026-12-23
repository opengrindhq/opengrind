def longest_palindrome_subseq(s: str) -> int:
    n = len(s)
    best = 0
    # Each bit of mask says whether that letter of s is kept.
    for mask in range(1 << n):
        picked = [i for i in range(n) if mask >> i & 1]
        kept = "".join(s[i] for i in picked)
        backwards = kept[::-1]
        if kept == backwards and len(kept) > best:
            best = len(kept)
    return best
