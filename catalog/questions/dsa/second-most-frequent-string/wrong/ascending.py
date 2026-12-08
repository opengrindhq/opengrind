from collections import Counter


def second_most_frequent(words: list[str]) -> str:
    # Wrong on purpose: sorts from least frequent to most frequent, then returns index 1.
    counts = Counter(words)
    if len(counts) < 2:
        return ""
    ranked = sorted(counts, key=lambda w: counts[w])
    return ranked[1]
