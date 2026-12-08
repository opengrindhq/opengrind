# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"packages": [rng.int(0, 100) for _ in range(N)]}


def full_row(rng):
    # Every bay holds the most units allowed, the largest total.
    return {"packages": [100] * N}


def sparse_row(rng):
    # Almost every bay is empty; fifty bays hold units at random places.
    packages = [0] * N
    for _ in range(50):
        packages[rng.int(0, N - 1)] = rng.int(1, 100)
    return {"packages": packages}
