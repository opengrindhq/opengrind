VOWELS = 'aeiou'


def longest_near_match(s: str, t: str) -> int:
    n, m = len(s), len(t)
    best = 0
    # Each diagonal pairs s[i] with t[i - shift].
    for shift in range(-(m - 1), n):
        lo, hi = max(0, shift), min(n, m + shift)
        left = lo
        soft = -1  # index of the allowed mismatch inside the window, if any
        for i in range(lo, hi):
            x, y = s[i], t[i - shift]
            if x != y:
                if (x in VOWELS) != (y in VOWELS):
                    left, soft = i + 1, -1
                    continue
                if soft >= left:
                    left = soft + 1
                soft = i
            best = max(best, i + 1 - left)
    return best
