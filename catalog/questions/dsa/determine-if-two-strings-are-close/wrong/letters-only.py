def close_strings(word1: str, word2: str) -> bool:
    # Wrong on purpose: checks which letters appear and never looks at how often.
    return set(word1) == set(word2)
