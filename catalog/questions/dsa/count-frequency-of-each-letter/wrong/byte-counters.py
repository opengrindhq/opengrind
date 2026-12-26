def letter_frequencies(s: str) -> list[int]:
    # Wrong on purpose: each count is kept in one byte, so it wraps around past 255.
    counts = [0] * 26
    for ch in s:
        slot = ord(ch) - ord("a")
        counts[slot] = (counts[slot] + 1) % 256
    return counts
