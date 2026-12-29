def minimum_deletions(word: str, k: int) -> int:
    # Wrong on purpose: never delete a letter completely, so the smallest count present is always the target.
    freq = {}
    for ch in word:
        freq[ch] = freq.get(ch, 0) + 1
    low = min(freq.values())
    cap = low + k
    cost = 0
    for letter, count in freq.items():
        cut = max(0, count - cap)
        cost += cut
    return cost
