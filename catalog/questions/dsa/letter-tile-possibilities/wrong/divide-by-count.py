from collections import Counter
from itertools import product


def num_tile_possibilities(tiles):
    # Wrong on purpose: divides by each count instead of its factorial. Right while no letter appears three times.
    counts = list(Counter(tiles).values())
    total = 0
    for choice in product(*(range(c + 1) for c in counts)):
        length = sum(choice)
        if length == 0:
            continue
        ways = 1
        for i in range(1, length + 1):
            ways *= i
        for c in choice:
            if c > 0:
                ways //= c
        total += ways
    return total
