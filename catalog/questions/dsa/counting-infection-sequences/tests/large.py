"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_sick(rng):
    # Forty sick people at random positions: many healthy stretches of many different lengths.
    return {"n": N, "sick": sorted(rng.sample(range(N), 40))}


def both_ends(rng):
    # The two ends are sick, so one stretch of 99,998 healthy people sits between them.
    return {"n": N, "sick": [0, N - 1]}


def every_thousand(rng):
    # A hundred sick people spaced a thousand apart: many equal stretches.
    return {"n": N, "sick": list(range(0, N, 1000))}
