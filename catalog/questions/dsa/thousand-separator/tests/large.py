"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_big(rng):
    return {"n": rng.int(100_000_000, 2_147_483_000)}


def random_huge(rng):
    return {"n": rng.int(1_000_000_001, 2_147_483_646)}
