def most_frequent_char(s: str) -> str:
    # Wrong on purpose: picks the leader while counting, so a tie goes to whoever reached that count first.
    counts = {}
    best = None
    for c in s:
        counts[c] = counts.get(c, 0) + 1
        if best is None or counts[c] > counts[best]:
            best = c
    return best
