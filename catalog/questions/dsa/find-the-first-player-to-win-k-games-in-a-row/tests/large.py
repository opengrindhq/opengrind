"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
SKILL_RANGE = list(range(1, 1_000_001))


def random_unique(rng):
    return {"skills": rng.sample(SKILL_RANGE, N), "k": 1_000_000_000}


def random_short_streak(rng):
    return {"skills": rng.sample(SKILL_RANGE, N), "k": rng.int(2, 60)}


def rising_big(rng):
    # Skills rise from 1 to 100,000, so the strongest player is the last one in the queue.
    return {"skills": [i + 1 for i in range(N)], "k": 1_000_000_000}
