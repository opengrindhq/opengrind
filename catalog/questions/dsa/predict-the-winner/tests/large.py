"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20


def twenty_random(rng):
    # Twenty numbers anywhere in the allowed range.
    return {"nums": [rng.int(0, 10_000_000) for _ in range(N)]}


def twenty_big(rng):
    # Twenty numbers close to the top of the range.
    return {"nums": [rng.int(9_000_000, 10_000_000) for _ in range(N)]}


def twenty_mixed(rng):
    # Each number is either zero or close to the top of the range, so the choice of ends matters a lot.
    return {"nums": [rng.int(9_000_000, 10_000_000) if rng.int(0, 1) == 0 else 0 for _ in range(N)]}
