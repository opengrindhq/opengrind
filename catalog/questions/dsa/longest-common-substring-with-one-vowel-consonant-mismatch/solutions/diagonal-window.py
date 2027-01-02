VOWELS = 'aeiou'


def longest_near_match(s: str, t: str) -> int:
    n, m = len(s), len(t)
    best = 0
    # Each shift is one way to line the strings up: s[i] faces t[i - shift].
    for shift in range(-(m - 1), n):
        lo, hi = max(0, shift), min(n, m + shift)
        left = lo  # where the window starts in s
        soft = -1  # where the window's one allowed mismatch is, or -1
        for i in range(lo, hi):
            j = i - shift
            x, y = s[i], t[j]
            if x != y:
                if (x in VOWELS) != (y in VOWELS):
                    left, soft = i + 1, -1  # no match may hold this pair
                else:
                    if soft >= left:
                        left = soft + 1  # drop only the older mismatch
                    soft = i
            length = i + 1 - left
            best = max(best, length)
    return best
