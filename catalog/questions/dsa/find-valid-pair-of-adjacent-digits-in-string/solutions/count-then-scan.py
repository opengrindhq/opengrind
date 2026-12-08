from collections import Counter


def find_valid_pair(s: str) -> str:
    counts = Counter(s)
    for i in range(len(s) - 1):
        a, b = s[i], s[i + 1]
        if a != b and counts[a] == int(a) and counts[b] == int(b):
            return s[i:i + 2]
    return ""
