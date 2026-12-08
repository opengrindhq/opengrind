N = 100_000


def random_big(rng):
    return {"blocks": [rng.int(1, 100_000) for _ in range(N)], "split": rng.int(1, 100_000)}


def rising_big(rng):
    # Block times rise by one each step, so the greedy merges across the whole row.
    return {"blocks": [i + 1 for i in range(N)], "split": rng.int(1, 100_000)}


def full_big(rng):
    # Every block and the split at the limit.
    return {"blocks": [100_000] * N, "split": 100_000}
