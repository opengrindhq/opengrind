def make_equal(words: list[str]) -> bool:
    n = len(words)
    counts: dict[str, int] = {}
    for w in words:
        for ch in w:
            counts[ch] = counts.get(ch, 0) + 1
    # Every letter must split into equal shares, one per word.
    return all(c % n == 0 for c in counts.values())
