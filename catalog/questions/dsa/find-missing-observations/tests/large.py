"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_rolls(rng):
    # Fair-die rolls, with a mean that is achievable for almost every draw.
    return {"rolls": [rng.int(1, 6) for _ in range(N)], "mean": 3, "n": N}


def all_sixes(rng):
    # Every recorded roll is 6, but the mean is 1, so the lost rolls would have to total far below n.
    return {"rolls": [6] * N, "mean": 1, "n": N}
