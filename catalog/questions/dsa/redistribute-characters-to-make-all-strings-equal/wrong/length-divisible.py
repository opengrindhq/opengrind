def make_equal(words: list[str]) -> bool:
    # Wrong on purpose: shares out the total length, and never looks at one letter on its own.
    total = sum(len(word) for word in words)
    return total % len(words) == 0
