# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_grid(rng):
    return {"mat": [[rng.int(1, 1_000_000) for _ in range(500)] for _ in range(400)], "k": rng.int(10**9, 10**10)}


def full_grid(rng):
    return {"mat": [[1_000_000] * 500 for _ in range(400)], "k": 1_000_000_000}


def small_grid(rng):
    return {"mat": [[rng.int(1, 9) for _ in range(500)] for _ in range(400)], "k": rng.int(1, 5_000_000)}
