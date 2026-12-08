# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000
LO = -1_000_000_000
HI = 1_000_000_000


def _readings(rng):
    return [rng.int(LO, HI) for _ in range(N)]


def sensor1_faulty(rng):
    # True readings, then sensor 1 drops one of them and ends with an arbitrary value.
    r = _readings(rng)
    k = rng.int(0, N - 1)
    s1 = r[:k] + r[k + 1:] + [rng.int(LO, HI)]
    return {"sensor1": s1, "sensor2": r}


def sensor2_faulty(rng):
    # Same as above with the roles swapped.
    r = _readings(rng)
    k = rng.int(0, N - 1)
    s2 = r[:k] + r[k + 1:] + [rng.int(LO, HI)]
    return {"sensor1": r, "sensor2": s2}


def no_defect(rng):
    # Identical readings: either sensor could be the faulty one, so the answer is -1.
    r = _readings(rng)
    return {"sensor1": r, "sensor2": list(r)}
