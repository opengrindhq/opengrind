from collections import Counter


def second_most_frequent(words: list[str]) -> str:
    # Wrong on purpose: ranks the words lowest count first, then returns the second one.
    counts = Counter(words)
    if len(counts) < 2:
        return ""
    ranked = sorted(counts, key=lambda word: counts[word])
    return ranked[1]
