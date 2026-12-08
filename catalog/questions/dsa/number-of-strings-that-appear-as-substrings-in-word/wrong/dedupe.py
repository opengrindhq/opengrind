def num_of_strings(patterns: list[str], word: str) -> int:
    # Wrong on purpose: a string listed twice is counted once.
    return sum(1 for p in set(patterns) if p in word)
