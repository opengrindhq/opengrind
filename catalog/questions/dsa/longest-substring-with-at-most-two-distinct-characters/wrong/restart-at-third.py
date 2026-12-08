def longest_two_distinct(s):
    counts = {}
    start = 0
    best = 0
    for i, ch in enumerate(s):
        if ch not in counts and len(counts) == 2:
            counts = {}
            start = i
        counts[ch] = counts.get(ch, 0) + 1
        best = max(best, i - start + 1)
    return best
