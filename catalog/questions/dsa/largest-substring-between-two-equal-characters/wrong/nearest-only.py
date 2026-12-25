def max_length_between_equal_characters(s: str) -> int:
    # Wrong on purpose: each letter's gap is only measured from its previous copy.
    best = -1
    last = {}
    for i, ch in enumerate(s):
        if ch in last:
            gap = i - last[ch] - 1
            best = max(best, gap)
        last[ch] = i
    return best
