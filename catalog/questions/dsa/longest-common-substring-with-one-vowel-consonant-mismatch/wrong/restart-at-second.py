def longest_near_match(s: str, t: str) -> int:
    # Wrong on purpose: a second allowed mismatch throws away the whole window and starts again at that pair.
    n, m = len(s), len(t)
    best = 0
    for shift in range(-(m - 1), n):
        lo, hi = max(0, shift), min(n, m + shift)
        left, soft = lo, -1
        for i in range(lo, hi):
            x, y = s[i], t[i - shift]
            if x != y:
                if (x in 'aeiou') != (y in 'aeiou'):
                    left, soft = i + 1, -1
                else:
                    if soft >= left:
                        left = i
                    soft = i
            best = max(best, i + 1 - left)
    return best
