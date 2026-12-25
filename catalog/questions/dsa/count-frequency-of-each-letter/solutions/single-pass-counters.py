def letter_frequencies(s: str) -> list[int]:
    counts = [0] * 26
    for ch in s:
        slot = ord(ch) - ord("a")
        counts[slot] += 1
    return counts
