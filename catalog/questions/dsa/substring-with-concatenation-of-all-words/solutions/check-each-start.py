from collections import Counter


def find_substring(s: str, words: list[str]) -> list[int]:
    k = len(words[0])
    m = len(words)
    total = k * m
    want = Counter(words)
    result = []
    for start in range(len(s) - total + 1):
        seen = Counter(s[start + j * k : start + (j + 1) * k] for j in range(m))
        if seen == want:
            result.append(start)
    return result
