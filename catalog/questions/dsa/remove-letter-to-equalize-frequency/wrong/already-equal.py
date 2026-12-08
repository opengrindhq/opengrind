def equal_frequency(word: str) -> bool:
    # Wrong on purpose: only checks whether the letters already agree, and never removes one.
    counts = {}
    for ch in word:
        counts[ch] = counts.get(ch, 0) + 1
    return len(set(counts.values())) == 1
