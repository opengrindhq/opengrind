# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_random(rng):
    return {"grid": [[rng.int(0, 1000) for _ in range(300)] for _ in range(300)]}


def max_flat(rng):
    return {"grid": [[1000] * 300 for _ in range(300)]}


def max_checker(rng):
    return {"grid": [[0 if (r + c) % 2 == 0 else 1000 for c in range(300)] for r in range(300)]}
