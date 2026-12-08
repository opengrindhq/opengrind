"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _distinct(rng, lo, hi, count):
    # Random fence positions in [lo, hi], all different, in shuffled order.
    seen = set()
    while len(seen) < count:
        seen.add(rng.int(lo, hi))
    values = sorted(seen)
    rng.shuffle(values)
    return values


def random_fields(rng):
    m = rng.int(10**8, 10**9)
    n = rng.int(10**8, 10**9)
    return {"m": m, "n": n, "h_fences": _distinct(rng, 2, m - 1, 600), "v_fences": _distinct(rng, 2, n - 1, 600)}


def multiples_field(rng):
    # Horizontal fences on whole millions and vertical ones just below them, so many distances line up.
    h_fences = [i * 1_000_000 for i in range(1, 601)]
    v_fences = [i * 1_000_000 - 1 for i in range(1, 601)]
    return {"m": 10**9, "n": 10**9, "h_fences": h_fences, "v_fences": v_fences}
