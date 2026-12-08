# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 300


def random_ids(rng):
    return {"task_ids": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": rng.int(2, 40)}


def few_values(rng):
    # Only three values, so most ids repeat many times.
    pool = [0, 7, 1_000_000_000]
    return {"task_ids": [pool[rng.int(0, 2)] for _ in range(N)], "k": rng.int(3, 12)}


def all_equal_big(rng):
    # One id everywhere at the largest value: every split pays for the same repeats.
    return {"task_ids": [1_000_000_000] * N, "k": 9}
