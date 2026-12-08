import sys


def remove_consecutive_duplicates(s: str) -> str:
    sys.setrecursionlimit(10000)
    for i in range(1, len(s)):
        if s[i] == s[i - 1]:
            # Search the shorter string again until no repeat is left.
            return remove_consecutive_duplicates(s[:i] + s[i + 1:])
    return s
