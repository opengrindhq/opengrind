"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _letters(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(N))


def random_max(rng):
    s = _letters(rng)
    return {"s": s, "shifts": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def all_max(rng):
    # Every shift at the limit, so each letter's total is large and the reduction matters.
    s = _letters(rng)
    return {"s": s, "shifts": [1_000_000_000] * N}


def small_steps(rng):
    s = _letters(rng)
    return {"s": s, "shifts": [rng.int(0, 25) for _ in range(N)]}
