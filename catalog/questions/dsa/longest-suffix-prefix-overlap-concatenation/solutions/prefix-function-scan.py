def prefix_function(s: str) -> list[int]:
    pi = [0] * len(s)
    k = 0
    for i in range(1, len(s)):
        while k > 0 and s[i] != s[k]:
            k = pi[k - 1]
        if s[i] == s[k]:
            k += 1
        pi[i] = k
    return pi


def overlap(a: str, b: str) -> int:
    # Longest prefix of b that is also a suffix of a.
    pi = prefix_function(b)
    k = 0
    for ch in a:
        if k == len(b):
            k = pi[k - 1]
        while k > 0 and b[k] != ch:
            k = pi[k - 1]
        if b[k] == ch:
            k += 1
    return k


def join_by_overlap(str1: str, str2: str) -> str:
    first = overlap(str1, str2)
    second = overlap(str2, str1)
    return str1 + str2 if first >= second else str2 + str1
