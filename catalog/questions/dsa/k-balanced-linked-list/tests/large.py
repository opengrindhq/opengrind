# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_list(rng):
    # Random values with a small random k: most lists fail somewhere.
    return {"head": [rng.int(-10_000, 10_000) for _ in range(N)], "k": rng.int(0, 1_000)}


def balanced_pairs(rng):
    # Each pair is a value and its negation, so the total is 0 and every gap is the pair's value.
    head = []
    for _ in range(N // 2):
        a = rng.int(-10_000, 10_000)
        head.append(a)
        head.append(-a)
    return {"head": head, "k": 10_000}


def full_list(rng):
    # Every node at 10,000, with k one below the largest gap, so the answer is false.
    return {"head": [10_000] * N, "k": 999_989_999}
