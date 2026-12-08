"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000
LOW = -1_000_000_000
HIGH = 1_000_000_000


def dense_random(rng):
    # Blocks of random length with random gaps, all inside the limits, with a random removed range.
    intervals = []
    t = LOW
    for _ in range(N):
        a = t + rng.int(1, 50_000)
        b = a + rng.int(1, 50_000)
        intervals.append([a, b])
        t = b
    ra = rng.int(LOW, 500_000_000)
    rb = rng.int(ra + 1, HIGH)
    return {"intervals": intervals, "to_be_removed": [ra, rb]}


def _stripes():
    # Evenly spaced intervals, 100,000 long with 100,000 gaps, from one end of the range to the other.
    return [[LOW + k * 200_000, LOW + k * 200_000 + 100_000] for k in range(N)]


def stripes(rng):
    return {"intervals": _stripes(), "to_be_removed": [-500_000_000, 500_000_000]}


def full_cover(rng):
    # The removed range covers everything, so nothing is left.
    return {"intervals": _stripes(), "to_be_removed": [LOW, HIGH]}
