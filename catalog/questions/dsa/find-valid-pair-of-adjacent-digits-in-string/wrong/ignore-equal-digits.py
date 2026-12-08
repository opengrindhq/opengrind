from collections import Counter


def find_valid_pair(s: str) -> str:
    # Wrong on purpose: forgets that the two digits of a pair must differ.
    counts = Counter(s)
    for i in range(len(s) - 1):
        a, b = s[i], s[i + 1]
        if counts[a] == int(a) and counts[b] == int(b):
            return s[i:i + 2]
    return ""
