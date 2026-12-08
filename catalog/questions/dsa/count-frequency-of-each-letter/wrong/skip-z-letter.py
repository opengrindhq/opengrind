def letter_frequencies(s: str) -> list[int]:
    # Wrong on purpose: the loop stops one letter early, so z is never counted.
    counts = [0] * 26
    for ch in s:
        index = ord(ch) - ord("a")
        if index < 25:
            counts[index] += 1
    return counts
