def max_length_between_equal_characters(s: str) -> int:
    # Wrong on purpose: the two equal letters are counted as part of the gap.
    best = -1
    first = {}
    for i, ch in enumerate(s):
        if ch in first:
            gap = i - first[ch]
            best = max(best, gap)
        else:
            first[ch] = i
    return best
