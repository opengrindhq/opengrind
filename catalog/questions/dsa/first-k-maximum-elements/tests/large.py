"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_row(rng):
    arr = [rng.int(0, 100_000) for _ in range(10_000)]
    return {"arr": arr, "k": rng.int(1, len(set(arr)))}


def few_values(rng):
    arr = [rng.int(0, 40) for _ in range(10_000)]
    return {"arr": arr, "k": rng.int(1, len(set(arr)))}


def all_distinct(rng):
    arr = rng.sample(list(range(0, 100_001)), 10_000)
    return {"arr": arr, "k": rng.int(1, 10_000)}
