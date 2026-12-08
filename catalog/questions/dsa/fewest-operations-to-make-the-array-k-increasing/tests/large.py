"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"arr": [rng.int(1, N) for _ in range(N)], "k": 1}


def random_values_large_k(rng):
    return {"arr": [rng.int(1, N) for _ in range(N)], "k": rng.int(2, 500)}


def nearly_sorted(rng):
    # Sorted values with a few hundred random overwrites, so nearly everything is already in order.
    arr = sorted(rng.int(1, N) for _ in range(N))
    for _ in range(300):
        arr[rng.int(0, N - 1)] = rng.int(1, N)
    return {"arr": arr, "k": 3}
