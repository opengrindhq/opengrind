"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) == 1 else "0" for _ in range(N))}


def halves(rng):
    return {"s": "0" * 500 + "1" * 500}


def alternating(rng):
    return {"s": "01" * 500}
