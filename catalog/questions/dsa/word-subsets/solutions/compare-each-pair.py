from collections import Counter


def word_subsets(words1: list[str], words2: list[str]) -> list[str]:
    out = []
    for a in words1:
        have = Counter(a)  # letter -> how many copies a has
        ok = True
        for b in words2:
            for letter, asks in Counter(b).items():
                has = have[letter]
                if has < asks:
                    ok = False  # b is not a part of a
                    break
            if not ok:
                break
        if ok:
            out.append(a)
    return out
