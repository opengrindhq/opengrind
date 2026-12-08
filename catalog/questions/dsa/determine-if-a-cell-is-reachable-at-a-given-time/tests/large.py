"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def _cells(rng):
    return rng.int(1, LIMIT), rng.int(1, LIMIT), rng.int(1, LIMIT), rng.int(1, LIMIT)


def random_all(rng):
    sx, sy, fx, fy = _cells(rng)
    return {"sx": sx, "sy": sy, "fx": fx, "fy": fy, "t": rng.int(0, LIMIT)}


def boundary_exact(rng):
    # t equals the longer gap: the fewest seconds that still reach the target.
    sx, sy, fx, fy = _cells(rng)
    t = max(abs(fx - sx), abs(fy - sy))
    return {"sx": sx, "sy": sy, "fx": fx, "fy": fy, "t": t}


def boundary_short(rng):
    # One second fewer than the longer gap: one step too few.
    sx, sy, fx, fy = _cells(rng)
    t = max(max(abs(fx - sx), abs(fy - sy)) - 1, 0)
    return {"sx": sx, "sy": sy, "fx": fx, "fy": fy, "t": t}
