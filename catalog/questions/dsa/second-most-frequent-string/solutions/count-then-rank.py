from collections import Counter


def second_most_frequent(words: list[str]) -> str:
    counts = Counter(words)
    if len(counts) < 2:
        return ""
    ranked = sorted(counts, key=lambda w: counts[w], reverse=True)
    return ranked[1]
