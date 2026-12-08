def num_of_strings(patterns: list[str], word: str) -> int:
    # Wrong on purpose: only a pattern that starts the word is counted.
    return sum(1 for p in patterns if word.startswith(p))
