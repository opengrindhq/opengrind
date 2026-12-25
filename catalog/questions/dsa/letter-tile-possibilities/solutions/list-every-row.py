from itertools import permutations


def num_tile_possibilities(tiles):
    rows = set()
    for k in range(1, len(tiles) + 1):
        # Every order of every k tiles, with equal letters still counted as separate tiles.
        arrangements = ["".join(picked) for picked in permutations(tiles, k)]
        rows.update(arrangements)  # the set drops the repeats
    return len(rows)
