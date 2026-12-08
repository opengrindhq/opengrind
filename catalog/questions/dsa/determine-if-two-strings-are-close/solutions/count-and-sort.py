from collections import Counter


def close_strings(word1: str, word2: str) -> bool:
    count1 = Counter(word1)
    count2 = Counter(word2)
    if set(count1) != set(count2):
        return False
    return sorted(count1.values()) == sorted(count2.values())
