def length_of_longest_substring(s: str) -> int:
    last_seen = {}
    best = left = 0
    for right, ch in enumerate(s):
        old = last_seen.get(ch, -1)  # where this character was last, or -1 if it is new
        if old >= left:
            left = old + 1
        last_seen[ch] = right
        length = right - left + 1
        best = max(best, length)
    return best
