def letter_frequencies(s: str) -> list[int]:
    # Wrong on purpose: each counter is kept in one byte, so it wraps around past 255.
    counts = [0] * 26
    for ch in s:
        i = ord(ch) - ord("a")
        counts[i] = (counts[i] + 1) % 256
    return counts
