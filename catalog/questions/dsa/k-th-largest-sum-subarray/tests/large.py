"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100


def random_row(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "k": rng.int(1, N * (N + 1) // 2)}


def all_negative_max(rng):
    # Every element is negative, so the smallest sum, the whole row, is the k-th largest when k is the total.
    return {"nums": [-1000] * N, "k": N * (N + 1) // 2}


def alternating_max(rng):
    # Big positive and negative values alternate, so many runs share the same middle sums.
    return {"nums": [1000 if i % 2 == 0 else -1000 for i in range(N)], "k": 2525}
