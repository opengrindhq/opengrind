# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_counts(rng):
    return {'counts': [rng.int(0, 10 ** 9) for _ in range(N)], 'target': rng.int(1, 10 ** 13)}


def all_max(rng):
    # Every bucket at the limit, so the answer is large and every bucket is above most markers.
    return {'counts': [10 ** 9] * N, 'target': 10 ** 13}


def skewed_row(rng):
    # One huge bucket and many small ones; the target stays below the total.
    counts = [10 ** 9] + [rng.int(0, 100) for _ in range(N - 1)]
    return {'counts': counts, 'target': rng.int(1, 10 ** 9 - 1)}


def rising_row(rng):
    # Buckets rise steadily, so the answer sits well inside the range.
    return {'counts': [i * 10_000 + 1 for i in range(N)], 'target': 2 * 10 ** 13}
