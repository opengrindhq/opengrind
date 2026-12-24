from collections import Counter


def find_clash(counts: list[int]) -> tuple[int, int]:
    for lower in range(len(counts)):
        for keep in range(lower):
            if counts[lower] > 0 and counts[lower] == counts[keep]:
                return keep, lower
    return -1, -1


def min_deletions(s: str) -> int:
    counts = list(Counter(s).values())
    deletions = 0
    while True:
        keep, lower = find_clash(counts)
        if lower == -1:
            break
        counts[lower] -= 1
        deletions += 1
    return deletions
