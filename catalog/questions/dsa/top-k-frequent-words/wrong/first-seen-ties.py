from collections import Counter


def top_k_frequent(words: list[str], k: int) -> list[str]:
    # Wrong on purpose: ties keep the order the words first appeared in, not alphabetical order.
    return [w for w, _ in Counter(words).most_common(k)]
