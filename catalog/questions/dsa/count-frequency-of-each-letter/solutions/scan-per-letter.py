def letter_frequencies(s: str) -> list[int]:
    counts = [0] * 26
    for i in range(26):
        letter = chr(ord("a") + i)
        # Read the whole string for this one letter.
        for ch in s:
            if ch == letter:
                counts[i] += 1
    return counts
