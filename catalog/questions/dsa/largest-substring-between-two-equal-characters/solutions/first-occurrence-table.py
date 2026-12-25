def max_length_between_equal_characters(s: str) -> int:
    first = {}
    best = -1
    for i, ch in enumerate(s):
        if ch in first:
            gap = i - first[ch] - 1
            best = max(best, gap)
        else:
            first[ch] = i
    return best
