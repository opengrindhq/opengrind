from collections import Counter


def word_subsets(words1: list[str], words2: list[str]) -> list[str]:
    out = []
    for a in words1:
        have = Counter(a)
        if all(all(have[ch] >= n for ch, n in Counter(b).items()) for b in words2):
            out.append(a)
    return out
