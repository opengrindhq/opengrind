"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _mix(rng, n):
    # Digits and stars in a mix: about one character in five is a star.
    out = []
    for _ in range(n):
        out.append("*" if rng.int(0, 4) == 0 else str(rng.int(0, 9)))
    return "".join(out)


def random_mix(rng):
    return {"s": _mix(rng, 60)}


def random_max(rng):
    return {"s": _mix(rng, N)}


def all_stars(rng):
    return {"s": "*" * N}
