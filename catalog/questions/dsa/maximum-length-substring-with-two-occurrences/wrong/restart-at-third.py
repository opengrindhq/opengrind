def maximum_length_substring(s: str) -> int:
    # Wrong on purpose: a third copy starts a fresh piece, throwing away the letters that still fit.
    counts = {}
    left = 0
    best = 0
    for right, ch in enumerate(s):
        counts[ch] = counts.get(ch, 0) + 1
        if counts[ch] > 2:
            best = max(best, right - left)
            left = right
            counts = {ch: 1}
        best = max(best, right - left + 1)
    return best
