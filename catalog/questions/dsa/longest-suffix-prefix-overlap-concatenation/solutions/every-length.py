def overlap(a: str, b: str) -> int:
    # Longest prefix of b that is also a suffix of a.
    n = len(a)
    for length in range(min(n, len(b)), 0, -1):
        start = n - length  # the suffix of this length begins here
        same = 0
        while same < length and a[start + same] == b[same]:
            same += 1
        missing = length - same  # letters not agreed on
        if missing == 0:
            return length
    return 0


def join_by_overlap(str1: str, str2: str) -> str:
    first = overlap(str1, str2)
    second = overlap(str2, str1)
    return str1 + str2 if first >= second else str2 + str1
