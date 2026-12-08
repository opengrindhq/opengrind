def minimum_deletions(word: str, k: int) -> int:
    # Wrong on purpose: never delete a letter completely, so the smallest count present is always the target.
    freq = {}
    for ch in word:
        freq[ch] = freq.get(ch, 0) + 1
    low = min(freq.values())
    return sum(max(0, c - low - k) for c in freq.values())
