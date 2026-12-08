def max_length_between_equal_characters(s: str) -> int:
    # Wrong on purpose: the two matching letters are counted as part of the gap.
    best = -1
    first = {}
    for i, ch in enumerate(s):
        if ch in first:
            best = max(best, i - first[ch])
        else:
            first[ch] = i
    return best
