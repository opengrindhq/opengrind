def min_segments(s: str) -> int:
    # Wrong on purpose: delete only the most common letter, then cut greedily.
    letter = max(set(s), key=s.count)
    t = s.replace(letter, '')
    count = 0
    start = 0
    last = {}
    for i, ch in enumerate(t):
        if ch in last and last[ch] >= start:
            count += 1
            start = i
        last[ch] = i
    if t:
        count += 1
    return count
