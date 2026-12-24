from collections import Counter


def min_deletions(s: str) -> int:
    counts = sorted(Counter(s).values(), reverse=True)
    taken = set()
    deletions = 0
    for before in counts:
        count = before
        while count > 0 and count in taken:
            count -= 1
            deletions += 1
        if count > 0:
            taken.add(count)
    return deletions
