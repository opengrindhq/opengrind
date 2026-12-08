# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def large_random(rng):
    # Random values in both arrays and random switch costs, all within the limits.
    return {
        "a": [rng.int(1, 10_000) for _ in range(N)],
        "b": [rng.int(1, 10_000) for _ in range(N)],
        "a_to_b": rng.int(0, 10_000),
        "b_to_a": rng.int(0, 10_000),
    }


def large_costly(rng):
    # Array b is cheap everywhere and the walk can start on b, so the best walk stays on b and never pays a_to_b.
    return {"a": [10_000] * N, "b": [1] * N, "a_to_b": 10_000, "b_to_a": 0}


def large_full(rng):
    # Every value at the limit with the largest switch cost: the largest possible answer, with no switches paid.
    return {"a": [10_000] * N, "b": [10_000] * N, "a_to_b": 10_000, "b_to_a": 10_000}
