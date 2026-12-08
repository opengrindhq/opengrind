# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.
N = 100_000


def random_costs(rng):
    # Random costs and a random free count, so the answer is not predictable.
    return {"costs": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": rng.int(0, 100_000)}


def max_costs(rng):
    # Every candy costs the most allowed, so every total is a multiple of 10^9.
    return {"costs": [1_000_000_000] * N, "k": 1}


def sorted_big(rng):
    # Costs rise steadily and are all distinct, with 7 free candies per purchase.
    return {"costs": [i * 10_000 + 1 for i in range(N)], "k": 7}


def many_free(rng):
    # Random costs with 99,999 free per purchase: one purchase takes all but the candy it pays for.
    return {"costs": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": 99_999}
