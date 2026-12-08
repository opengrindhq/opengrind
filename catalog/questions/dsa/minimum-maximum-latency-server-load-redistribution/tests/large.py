# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"capacities": [rng.int(0, 10_000) for _ in range(N)], "loads": [rng.int(0, 10_000) for _ in range(N)]}


def half_split(rng):
    # Left half overloaded by 5,000 each, right half empty with 5,000 spare each: total matches exactly.
    half = N // 2
    return {"capacities": [5_000] * N, "loads": [10_000] * half + [0] * (N - half)}


def all_full(rng):
    # Every server overloaded and none has spare room: the answer is -1.
    return {"capacities": [0] * N, "loads": [10_000] * N}
