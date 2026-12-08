# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    costs = [rng.int(0, 10_000) for _ in range(N)]
    types = [rng.int(0, 1) for _ in range(N)]
    return {'costs': costs, 'types': types, 'budget': rng.int(100_000_000, 500_000_000), 'fee': rng.int(0, 10_000_000)}


def rising_row(rng):
    # Costs rise steadily and the types alternate, so both types are spread over the whole range.
    costs = [i * 10_000 // N for i in range(N)]
    types = [i % 2 for i in range(N)]
    return {'costs': costs, 'types': types, 'budget': 200_000_000, 'fee': 150_000_000}


def full_free(rng):
    # Every item is type 0 and costs the limit, so the answer is the largest possible count.
    return {'costs': [10_000] * N, 'types': [0] * N, 'budget': 1_000_000_000, 'fee': 1_000_000_000}
