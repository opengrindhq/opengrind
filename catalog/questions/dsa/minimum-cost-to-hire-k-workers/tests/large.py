"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 10_000


def _pool(rng):
    quality = [rng.int(1, 10_000) for _ in range(N)]
    wage = [rng.int(1, 10_000) for _ in range(N)]
    return quality, wage


def random_pool(rng):
    quality, wage = _pool(rng)
    return {"quality": quality, "wage": wage, "k": rng.int(1, N)}


def half_pool(rng):
    quality, wage = _pool(rng)
    return {"quality": quality, "wage": wage, "k": N // 2}


def all_hired(rng):
    # Every worker is hired: the group is the whole pool, paid at the highest rate in it.
    quality, wage = _pool(rng)
    return {"quality": quality, "wage": wage, "k": N}
