from collections import Counter


def close_strings(word1: str, word2: str) -> bool:
    # Wrong on purpose: every letter must keep its own count, so exchanging two letters is never allowed.
    return Counter(word1) == Counter(word2)
