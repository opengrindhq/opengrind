"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def feasible(rng):
    # Pairs that all add up to the same total, shuffled, so an equal split always exists.
    total = rng.int(2, 2000)
    lo = max(1, total - 1000)
    hi = min(1000, total - 1)
    skills = []
    for _ in range(N // 2):
        a = rng.int(lo, hi)
        skills += [a, total - a]
    rng.shuffle(skills)
    return {"skill": skills}


def scattered(rng):
    # Random skills from 1 to 1000. An equal split is almost never possible.
    return {"skill": [rng.int(1, 1000) for _ in range(N)]}


def all_thousand(rng):
    # Every skill is 1000, so each team's chemistry is a million and the total is far past 32 bits.
    return {"skill": [1000] * N}
