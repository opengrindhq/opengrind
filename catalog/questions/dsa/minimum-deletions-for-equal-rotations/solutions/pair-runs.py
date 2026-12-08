from itertools import groupby

DIGITS = "0123456789"


def min_deletions(s: str) -> int:
    best = max(s.count(d) for d in DIGITS)
    for x in DIGITS:
        for y in DIGITS:
            if x < y:
                drop = "".join(d for d in DIGITS if d != x and d != y)
                kept = s.translate(str.maketrans("", "", drop))
                runs = sum(1 for _ in groupby(kept))
                best = max(best, runs - runs % 2)
    return len(s) - best
