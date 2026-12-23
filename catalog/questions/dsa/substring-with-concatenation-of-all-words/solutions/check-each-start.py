from collections import Counter


def find_substring(s: str, words: list[str]) -> list[int]:
    k = len(words[0])
    m = len(words)
    total = k * m  # the length of a joined run
    want = Counter(words)
    result = []
    for start in range(len(s) - total + 1):
        pieces = [s[start + j * k : start + (j + 1) * k] for j in range(m)]
        seen = Counter(pieces)
        if seen == want:
            result.append(start)
    return result
