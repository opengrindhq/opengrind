def count_substrings(s: str, t: str) -> int:
    # Wrong on purpose: only counts pieces where t appears as one unbroken run of letters.
    n = len(s)
    total = 0
    for l in range(n):
        for r in range(l, n):
            if t not in s[l:r + 1]:
                total += 1
    return total
