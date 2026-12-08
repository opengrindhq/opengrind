"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
HALF = N // 2


def paired_storm(rng):
    # The first half of the days fills 50,000 different lakes. The second half is 25,000 pairs of a dry day
    # and a refill of one of those lakes, so a plan exists and every refill needs a dry day of its own.
    lakes = rng.sample(range(1, 10**9 + 1), HALF)
    refills = list(range(HALF))
    rng.shuffle(refills)
    rains = list(lakes)
    for k in range(HALF // 2):
        rains.append(0)
        rains.append(lakes[refills[k]])
    return {"rains": rains}


def sparse_rains(rng):
    # Three days in four are dry, and each rain lands on one of a billion lakes, so repeats are rare.
    return {"rains": [rng.int(1, 10**9) if rng.int(1, 4) == 1 else 0 for _ in range(N)]}


def random_storm(rng):
    # Every day is a rain on one of 40 lakes or, rarely, a dry day, so the lakes flood early.
    return {"rains": [rng.int(0, 40) for _ in range(N)]}
