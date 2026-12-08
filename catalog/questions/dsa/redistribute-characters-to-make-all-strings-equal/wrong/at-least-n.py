def make_equal(words: list[str]) -> bool:
    # Wrong on purpose: checks that each letter has at least one copy per word, not an even split.
    n = len(words)
    counts: dict[str, int] = {}
    for w in words:
        for ch in w:
            counts[ch] = counts.get(ch, 0) + 1
    return all(c >= n for c in counts.values())
