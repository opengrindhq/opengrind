def equal_frequency(word: str) -> bool:
    # Wrong on purpose: only ever removes a copy of the most frequent letter.
    counts = {}
    for ch in word:
        counts[ch] = counts.get(ch, 0) + 1
    top = max(counts, key=counts.get)
    counts[top] -= 1
    present = {n for n in counts.values() if n > 0}
    return len(present) == 1
