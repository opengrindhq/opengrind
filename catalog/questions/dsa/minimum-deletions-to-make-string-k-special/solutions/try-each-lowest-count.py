def minimum_deletions(word: str, k: int) -> int:
    freq = {}
    for ch in word:
        freq[ch] = freq.get(ch, 0) + 1
    counts = list(freq.values())
    best = len(word)
    for low in set(counts):
        cap = low + k  # the most copies any letter may keep
        removed = 0
        trimmed = 0
        for c in counts:
            if c < low:
                removed += c  # too rare to keep: delete the whole letter
            else:
                trimmed += max(0, c - cap)  # trim down to the cap
        cost = removed + trimmed
        best = min(best, cost)
    return best
