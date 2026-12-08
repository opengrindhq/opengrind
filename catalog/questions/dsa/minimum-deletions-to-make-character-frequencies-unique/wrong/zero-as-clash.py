from collections import Counter


def min_deletions(s: str) -> int:
    # Wrong on purpose: a count of zero is kept as taken, so a letter removed entirely still blocks the next one.
    taken = set()
    deletions = 0
    for count in sorted(Counter(s).values(), reverse=True):
        while count in taken:
            count -= 1
            deletions += 1
        taken.add(count)
    return deletions
