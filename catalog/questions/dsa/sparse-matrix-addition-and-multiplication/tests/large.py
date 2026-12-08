"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Each matrix is 1000 by 1000 with 20000 stored entries."""


def big_random(rng):
    a = [[p // 1000, p % 1000, rng.int(1, 1000) * (-1 if rng.int(0, 1) else 1)] for p in rng.sample(range(1000000), 20000)]
    d = [[p // 1000, p % 1000, rng.int(1, 1000) * (-1 if rng.int(0, 1) else 1)] for p in rng.sample(range(1000000), 20000)]
    b = [[p // 1000, p % 1000, rng.int(1, 1000) * (-1 if rng.int(0, 1) else 1)] for p in rng.sample(range(1000000), 20000)]
    return {'calls': ['SparseMatrix', 'add', 'multiply'], 'inputs': [[1000, 1000, a], [d], [b, 1000]]}


def big_cancel(rng):
    # The second matrix is the negative of the first, so every sum is zero and the sum is empty.
    a = [[p // 1000, p % 1000, rng.int(1, 1000)] for p in rng.sample(range(1000000), 20000)]
    d = [[r, c, -v] for r, c, v in a]
    rng.shuffle(d)
    b = [[p // 1000, p % 1000, rng.int(1, 1000)] for p in rng.sample(range(1000000), 20000)]
    return {'calls': ['SparseMatrix', 'add', 'multiply'], 'inputs': [[1000, 1000, a], [d], [b, 1000]]}


def big_limits(rng):
    # Every value at the limit, so the largest sums and products are reached.
    a = [[p // 1000, p % 1000, 1000] for p in rng.sample(range(1000000), 20000)]
    d = [[p // 1000, p % 1000, 1000] for p in rng.sample(range(1000000), 20000)]
    b = [[p // 1000, p % 1000, 1000] for p in rng.sample(range(1000000), 20000)]
    return {'calls': ['SparseMatrix', 'add', 'multiply'], 'inputs': [[1000, 1000, a], [d], [b, 1000]]}
