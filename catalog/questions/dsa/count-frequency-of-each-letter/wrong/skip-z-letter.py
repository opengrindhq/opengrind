def letter_frequencies(s: str) -> list[int]:
    # Wrong on purpose: only slots 0 to 24 are used, so z is never counted.
    counts = [0] * 26
    for ch in s:
        slot = ord(ch) - ord("a")
        if slot < 25:
            counts[slot] += 1
    return counts
