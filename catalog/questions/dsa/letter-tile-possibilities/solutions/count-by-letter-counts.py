from collections import Counter
from itertools import product
from math import factorial


def num_tile_possibilities(tiles):
    counts = list(Counter(tiles).values())
    total = 0
    # Each choice takes some tiles of every letter. Those tiles lay out in length! / (c1! c2! ...) distinct rows.
    for choice in product(*(range(c + 1) for c in counts)):
        length = sum(choice)
        if length == 0:
            continue
        arrangements = factorial(length)
        for c in choice:
            arrangements //= factorial(c)
        total += arrangements
    return total
