from itertools import permutations


def num_tile_possibilities(tiles):
    rows = set()
    for k in range(1, len(tiles) + 1):
        for row in permutations(tiles, k):
            rows.add(row)
    return len(rows)
