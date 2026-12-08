def score_of_string(s: str) -> int:
    # Wrong on purpose: treats the alphabet as a circle, so z and a are one step apart.
    total = 0
    for i in range(1, len(s)):
        d = abs(ord(s[i]) - ord(s[i - 1]))
        total += min(d, 26 - d)
    return total
