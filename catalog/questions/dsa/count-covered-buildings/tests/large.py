# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def large_grid(rng):
    n = 1000
    cells = rng.sample(range(n * n), 100_000)
    return {'n': n, 'xs': [c // n + 1 for c in cells], 'ys': [c % n + 1 for c in cells]}


def full_row(rng):
    n = 100_000
    return {'n': n, 'xs': [i + 1 for i in range(n)], 'ys': [50_000] * n}


def permutation(rng):
    n = 100_000
    perm = list(range(1, n + 1))
    rng.shuffle(perm)
    return {'n': n, 'xs': list(range(1, n + 1)), 'ys': perm}
