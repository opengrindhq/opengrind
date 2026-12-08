"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_teams(rng):
    # Random scores and random ages across the whole range.
    return {
        "scores": [rng.int(1, 1_000_000) for _ in range(N)],
        "ages": [rng.int(1, 1_000) for _ in range(N)],
    }


def few_ages(rng):
    # Random scores, but only four ages, so many players share an age.
    return {
        "scores": [rng.int(1, 1_000_000) for _ in range(N)],
        "ages": [rng.int(1, 4) for _ in range(N)],
    }


def same_age(rng):
    # Everyone is the same age, so nobody clashes and the answer is the sum of every score.
    return {
        "scores": [rng.int(1, 1_000_000) for _ in range(N)],
        "ages": [1_000] * N,
    }


def top_scores(rng):
    # Every score at the limit and every age different: the largest possible answer.
    return {
        "scores": [1_000_000] * N,
        "ages": list(range(1, N + 1)),
    }
