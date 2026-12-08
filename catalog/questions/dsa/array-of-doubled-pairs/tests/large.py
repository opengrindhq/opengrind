"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 30_000


def random_pairs(rng):
    values = []
    for _ in range(N // 2):
        x = rng.int(-50_000, 50_000)
        values.extend([x, 2 * x])
    rng.shuffle(values)
    return {"arr": values}


def broken_pairs(rng):
    values = random_pairs(rng)["arr"]
    values[0] = 99_999
    return {"arr": values}


def small_dense(rng):
    return {"arr": [rng.int(-8, 8) for _ in range(N)]}
