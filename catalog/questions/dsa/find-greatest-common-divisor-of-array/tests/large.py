"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_thousand(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def shared_factor(rng):
    # Every value is a multiple of one shared factor, so the answer is at least that factor.
    g = rng.int(1, 20)
    return {"nums": [g * rng.int(1, 1000 // g) for _ in range(N)]}
