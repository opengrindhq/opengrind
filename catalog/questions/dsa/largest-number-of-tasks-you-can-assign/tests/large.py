"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def small_random(rng):
    m = rng.int(1, 6)
    return {
        "tasks": [rng.int(0, 9) for _ in range(rng.int(1, 6))],
        "workers": [rng.int(0, 9) for _ in range(m)],
        "pills": rng.int(0, m),
        "strength": rng.int(0, 9),
    }


def long_spread(rng):
    # Tasks and workers both spread over the whole range, with a random number of pills.
    return {
        "tasks": [rng.int(0, 10**9) for _ in range(N)],
        "workers": [rng.int(0, 10**9) for _ in range(N)],
        "pills": rng.int(0, N),
        "strength": rng.int(0, 10**9),
    }


def long_flat(rng):
    # Every task needs the largest strength; the workers are spread out, and a few pills are handed out.
    return {
        "tasks": [10**9] * N,
        "workers": [rng.int(0, 10**9) for _ in range(N)],
        "pills": rng.int(0, 1000),
        "strength": rng.int(0, 10**9),
    }


def long_pills(rng):
    # Small values, so many tasks sit within reach of a pill: the binary search does real work.
    return {
        "tasks": [rng.int(0, 10000) for _ in range(N)],
        "workers": [rng.int(0, 10000) for _ in range(N)],
        "pills": 25000,
        "strength": 5000,
    }
