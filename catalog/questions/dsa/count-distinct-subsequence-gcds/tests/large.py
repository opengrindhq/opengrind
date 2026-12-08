"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 200_000


def medium_random(rng):
    return {"nums": [rng.int(1, 60) for _ in range(40)]}


def repeats(rng):
    # Only three values, each repeated many times in a random order.
    return {"nums": [rng.int(0, 2) * 3 + 6 for _ in range(60)]}


def random_values(rng):
    return {"nums": [rng.int(1, TOP) for _ in range(N)]}


def even_values(rng):
    # Every even value from 2 to 200,000, once each, in a random order.
    p = list(range(2, TOP + 1, 2))
    rng.shuffle(p)
    return {"nums": p[:N]}


def top_values(rng):
    # Values packed against the largest allowed value.
    return {"nums": [rng.int(TOP - 1000, TOP) for _ in range(N)]}
