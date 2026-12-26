def score_of_string(s: str) -> int:
    total = 0
    for i in range(1, len(s)):  # the first letter has no letter before it
        before = ord(s[i - 1])
        here = ord(s[i])
        gap = abs(here - before)
        total += gap
    return total
