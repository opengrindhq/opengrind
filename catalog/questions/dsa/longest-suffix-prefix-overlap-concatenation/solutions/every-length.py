def agreeing(a: str, start: int, b: str) -> int:
    # How many letters agree from the front when b is laid under a at start.
    i = 0
    while start + i < len(a) and a[start + i] == b[i]:
        i += 1
    return i


def overlap(a: str, b: str) -> int:
    # Longest prefix of b that is also a suffix of a.
    n = len(a)
    for length in range(min(n, len(b)), 0, -1):
        start = n - length  # the suffix of this length begins here
        same = agreeing(a, start, b)
        if same == length:
            return length
    return 0


def join_by_overlap(str1: str, str2: str) -> str:
    first = overlap(str1, str2)
    second = overlap(str2, str1)
    return str1 + str2 if first >= second else str2 + str1
