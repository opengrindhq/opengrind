from collections import Counter


def min_deletions(s: str) -> int:
    # Wrong on purpose: a clashing count is lowered once, then kept without checking it again.
    taken = set()
    deletions = 0
    for count in sorted(Counter(s).values(), reverse=True):
        if count in taken:
            count -= 1
            deletions += 1
        if count > 0:
            taken.add(count)
    return deletions
