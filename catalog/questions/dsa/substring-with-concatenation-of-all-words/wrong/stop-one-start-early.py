from collections import Counter


def find_substring(s: str, words: list[str]) -> list[int]:
    # Wrong on purpose: the start range stops one short of the last possible start.
    k = len(words[0])
    m = len(words)
    total = k * m
    want = Counter(words)
    result = []
    for start in range(len(s) - total):
        seen = Counter(s[start + j * k : start + (j + 1) * k] for j in range(m))
        if seen == want:
            result.append(start)
    return result
