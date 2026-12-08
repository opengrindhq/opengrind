"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_stack(rng):
    return {"stack": [rng.int(-2147483648, 2147483647) for _ in range(N)]}


def sorted_up(rng):
    return {"stack": list(range(1, N + 1))}


def sorted_down(rng):
    return {"stack": list(range(N, 0, -1))}
