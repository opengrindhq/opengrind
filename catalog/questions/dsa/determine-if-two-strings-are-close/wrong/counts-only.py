from collections import Counter


def close_strings(word1: str, word2: str) -> bool:
    # Wrong on purpose: compares the sorted counts and never checks which letters are used.
    return sorted(Counter(word1).values()) == sorted(Counter(word2).values())
