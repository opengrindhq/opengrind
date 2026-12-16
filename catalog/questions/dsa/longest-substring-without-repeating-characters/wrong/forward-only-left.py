def length_of_longest_substring(s: str) -> int:
    # Wrong on purpose: jumps the left edge to the old copy's spot even when that spot is already behind it.
    last_seen = {}
    best = 0
    left = 0
    for right, ch in enumerate(s):
        if ch in last_seen:
            left = last_seen[ch] + 1
        last_seen[ch] = right
        best = max(best, right - left + 1)
    return best
