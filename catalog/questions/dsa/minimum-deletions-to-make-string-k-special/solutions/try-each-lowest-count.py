def minimum_deletions(word: str, k: int) -> int:
    freq = {}
    for ch in word:
        freq[ch] = freq.get(ch, 0) + 1
    counts = list(freq.values())
    best = len(word)
    for low in set(counts):
        cost = 0
        for c in counts:
            if c < low:
                cost += c  # too rare to keep: delete the whole letter
            else:
                cost += max(0, c - low - k)  # trim down to low + k
        best = min(best, cost)
    return best
