# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_keys(rng):
    return {"notes": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(0, 200)}


def random_wide(rng):
    return {"notes": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(5_000, 10_000)}


def climb(rng):
    # Keys rise slowly, with a little jitter, so the groups are long and the reset happens rarely.
    return {"notes": [min(10_000, i // 10 + rng.int(0, 1)) for i in range(N)], "k": 6}
