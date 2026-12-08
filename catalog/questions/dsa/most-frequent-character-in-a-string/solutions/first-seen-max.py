def most_frequent_char(s: str) -> str:
    counts = {}
    for c in s:
        counts[c] = counts.get(c, 0) + 1
    best = s[0]
    for c in s:
        if counts[c] > counts[best]:
            best = c
    return best
