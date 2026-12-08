"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 30_000
LIMIT = 2_147_483_647


def random_both(rng):
    return {"g": [rng.int(1, LIMIT) for _ in range(N)], "s": [rng.int(1, LIMIT) for _ in range(N)]}


def skewed_sizes(rng):
    # Big needs and small cookies: almost every child goes unfed, so the answer is close to 0.
    return {"g": [rng.int(1, LIMIT) for _ in range(N)], "s": [rng.int(1, 1000) for _ in range(N)]}


def max_equal(rng):
    # Every need and every size at the top of the range: every child can be satisfied.
    return {"g": [LIMIT] * N, "s": [LIMIT] * N}
