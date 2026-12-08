"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_mix(rng):
    return {"nums": [rng.int(1, 200) for _ in range(N)], "k": rng.int(20, 80), "p": rng.int(2, 20)}


def repeat_pattern(rng):
    # Only three values in use, so most subarrays repeat an earlier one.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": rng.int(5, 40), "p": 2}


def all_big(rng):
    # Every element is the largest value and divides itself, so only the length limit matters.
    return {"nums": [200] * N, "k": 100, "p": 200}
