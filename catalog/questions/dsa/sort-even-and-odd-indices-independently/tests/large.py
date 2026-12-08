"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100  # the length limit


def random_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}


def ramp_up(rng):
    return {"nums": [i + 1 for i in range(N)]}


def near_top(rng):
    return {"nums": [rng.int(95, 100) for _ in range(N)]}
