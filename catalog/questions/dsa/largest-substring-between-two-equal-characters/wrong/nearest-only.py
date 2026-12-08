def max_length_between_equal_characters(s: str) -> int:
    # Wrong on purpose: each letter is only compared with its previous occurrence.
    best = -1
    last = {}
    for i, ch in enumerate(s):
        if ch in last:
            best = max(best, i - last[ch] - 1)
        last[ch] = i
    return best
