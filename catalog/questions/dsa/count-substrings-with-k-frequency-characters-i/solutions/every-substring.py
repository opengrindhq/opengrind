from collections import Counter


def number_of_substrings(s, k):
    n = len(s)
    total = 0
    for start in range(n):
        for end in range(start + 1, n + 1):
            if max(Counter(s[start:end]).values()) >= k:
                total += 1
    return total
