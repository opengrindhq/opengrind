# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def wide_strip(rng):
    # Two rows of 100,000 values: one ring of 200,000 cells.
    rows = [[rng.int(-1000000000, 1000000000) for _ in range(100000)] for _ in range(2)]
    return {'matrix': rows, 'k': rng.int(1, 100000)}


def tall_strip(rng):
    # 100,000 rows of two values each.
    rows = [[rng.int(-1000000000, 1000000000), rng.int(-1000000000, 1000000000)] for _ in range(100000)]
    return {'matrix': rows, 'k': rng.int(1, 100000)}


def square_block(rng):
    # 447 * 447 = 199,809 cells, just under 200,000.
    side = 447
    rows = [[rng.int(-1000000000, 1000000000) for _ in range(side)] for _ in range(side)]
    return {'matrix': rows, 'k': rng.int(1, 100000)}
