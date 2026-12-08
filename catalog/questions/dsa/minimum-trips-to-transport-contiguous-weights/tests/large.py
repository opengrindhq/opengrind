# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000
K = 1_000_000_000


def random_row(rng):
    # Random weights up to the capacity: trips of varied sizes.
    return {"weights": [rng.int(1, K) for _ in range(N)], "k": K}


def rising_row(rng):
    # Weights climb steadily, so each trip is cut at a different place.
    return {"weights": [1 + i * 10_000 for i in range(N)], "k": K}


def full_trucks(rng):
    # Every ten weights exactly fill a truck of capacity 10,000.
    return {"weights": [1_000] * N, "k": 10_000}
