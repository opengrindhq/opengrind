# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_array(rng):
    arr = [rng.int(1, 1000000) for _ in range(N)]
    return {"arr": arr, "start": rng.int(0, N - 1), "x": rng.int(1, 1000000)}


def powers_of_two(rng):
    # Only powers of two, so many doubled values exist and the walk keeps finding targets.
    arr = [1 << rng.int(0, 19) for _ in range(N)]
    return {"arr": arr, "start": rng.int(0, N - 1), "x": rng.int(1, 1000000)}


def full_row(rng):
    # Every value at the limit, so no jump is ever possible.
    return {"arr": [1000000] * N, "start": N // 2, "x": 1000000}
