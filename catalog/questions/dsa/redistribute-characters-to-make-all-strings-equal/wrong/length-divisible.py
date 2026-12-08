def make_equal(words: list[str]) -> bool:
    # Wrong on purpose: checks only the total number of letters, not each letter.
    total = sum(len(w) for w in words)
    return total % len(words) == 0
