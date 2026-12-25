def check_almost_equivalent(word1: str, word2: str) -> bool:
    # Wrong on purpose: a gap of exactly three is treated as too large.
    counts = [0] * 26
    for ch in word1:
        slot = ord(ch) - ord("a")
        counts[slot] += 1
    for ch in word2:
        slot = ord(ch) - ord("a")
        counts[slot] -= 1
    return all(abs(c) < 3 for c in counts)
