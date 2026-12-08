"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300


def random_jobs(rng):
    return {"job_difficulty": [rng.int(0, 1000) for _ in range(N)], "d": 10}


def rising_jobs(rng):
    # Difficulty climbs steadily, so the hardest job of each day keeps moving along the line.
    return {"job_difficulty": [i * 1000 // N for i in range(N)], "d": 10}


def flat_jobs(rng):
    # Every job at the limit and the most days: the largest possible total, 10 x 1000.
    return {"job_difficulty": [1000] * N, "d": 10}
