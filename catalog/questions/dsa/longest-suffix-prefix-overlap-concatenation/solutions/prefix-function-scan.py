def fail_table(s: str) -> list[int]:
    # table[i] is the length of the longest shorter prefix of s that also ends at letter i.
    table = [0] * len(s)
    k = 0
    for i in range(1, len(s)):
        while k > 0 and s[i] != s[k]:
            k = table[k - 1]
        if s[i] == s[k]:
            k += 1
        table[i] = k
    return table


def overlap(a: str, b: str) -> int:
    # Longest prefix of b that is also a suffix of a.
    n, m = len(a), len(b)
    fail = fail_table(b)
    k = 0
    for i, ch in enumerate(a):
        if k == m:
            k = fail[k - 1]
        while k > 0 and b[k] != ch:
            k = fail[k - 1]
        if b[k] == ch:
            k += 1
        start = i - k + 1  # the earliest start in a that still fits b
    return n - start


def join_by_overlap(str1: str, str2: str) -> str:
    first = overlap(str1, str2)
    second = overlap(str2, str1)
    return str1 + str2 if first >= second else str2 + str1
