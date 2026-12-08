# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100


def random_matrix(rng):
    return {"matrix": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def few_zeros(rng):
    # Nearly all ones, with a handful of zeros scattered at random.
    m = [[1] * N for _ in range(N)]
    for _ in range(5):
        m[rng.int(0, N - 1)][rng.int(0, N - 1)] = 0
    return {"matrix": m}


def all_ones(rng):
    # No zeros at all: nothing flips, at the largest size.
    return {"matrix": [[1] * N for _ in range(N)]}
