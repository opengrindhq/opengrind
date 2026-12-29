from itertools import combinations


def max_removal_score(s: str) -> int:
    # Wrong on purpose: always takes one of the longest pieces that reads the same both ways.
    here = list(range(len(s)))
    total = 0
    while here:
        piece = longest_piece(s, here)
        total += len(piece) ** 2
        here = [i for i in here if i not in piece]
    return total


def longest_piece(s, here):
    sizes = range(len(here), 0, -1)
    return next(p for k in sizes for p in combinations(here, k) if [s[i] for i in p] == [s[i] for i in p][::-1])
