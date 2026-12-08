import sys


def remove_consecutive_duplicates(s: str) -> str:
    sys.setrecursionlimit(10000)
    kept = []

    def walk(i: int) -> None:
        if i == len(s):
            return
        # A letter that matches the one before it in the original string continues a run, so it goes.
        if i == 0 or s[i] != s[i - 1]:
            kept.append(s[i])
        walk(i + 1)

    walk(0)
    return "".join(kept)
