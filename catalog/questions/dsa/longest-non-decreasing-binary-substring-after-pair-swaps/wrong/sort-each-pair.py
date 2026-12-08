def longest_sorted_substring(s: str) -> int:
    # Wrong on purpose: sort every pair so 0 comes first, then take the longest non-decreasing run.
    t = ''.join(''.join(sorted(s[i:i + 2])) for i in range(0, len(s), 2))
    best = cur = 1
    for i in range(1, len(t)):
        cur = cur + 1 if t[i - 1] <= t[i] else 1
        best = max(best, cur)
    return best
