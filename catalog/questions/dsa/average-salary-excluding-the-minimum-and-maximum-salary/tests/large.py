"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_salaries(rng):
    return {"salary": rng.sample(list(range(1000, 1_000_001)), N)}


def extreme_salaries(rng):
    # The lowest and highest possible salaries, plus 98 different ones in between.
    middle = rng.sample(list(range(1001, 999_999)), N - 2)
    return {"salary": [1000, 1_000_000] + middle}


def ascending_salaries(rng):
    return {"salary": [1000 + 9000 * i for i in range(N)]}
