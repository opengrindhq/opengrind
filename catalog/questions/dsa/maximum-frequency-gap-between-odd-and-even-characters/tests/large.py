"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_digits(rng):
    s = "".join(str(rng.int(0, 4)) for _ in range(N))
    return {"s": s, "k": rng.int(1, 40)}


def skewed_digits(rng):
    # Mostly zeros, with the other digits sprinkled in.
    s = "".join("0" if rng.int(0, 9) < 8 else str(rng.int(1, 4)) for _ in range(N))
    return {"s": s, "k": rng.int(1, 300)}


def long_window(rng):
    s = "".join(str(rng.int(0, 4)) for _ in range(N))
    return {"s": s, "k": rng.int(10_000, 20_000)}
