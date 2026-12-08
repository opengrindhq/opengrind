def most_frequent_char(s: str) -> str:
    # Wrong on purpose: a later character replaces the best one on a tie.
    counts = {}
    best = None
    for c in s:
        counts[c] = counts.get(c, 0) + 1
        if counts[c] >= counts.get(best, 0):
            best = c
    return best
