def longest_palindrome_subseq(s: str) -> int:
    # Wrong on purpose: expands around each centre, so only neighbouring letters can form the palindrome.
    best = 1 if s else 0
    n = len(s)
    for centre in range(n):
        for lo, hi in ((centre, centre), (centre, centre + 1)):
            while lo >= 0 and hi < n and s[lo] == s[hi]:
                best = max(best, hi - lo + 1)
                lo -= 1
                hi += 1
    return best
