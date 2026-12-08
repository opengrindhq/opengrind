# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 1000


def random_row(rng):
    return {'nums': [rng.int(-1_000_000, 1_000_000) for _ in range(N)]}


def planted_row(rng):
    # Four pieces with the same sum, separated by three values at random.
    target = 5000
    arr = [0] * N
    pieces = [(0, 100), (101, 299), (401, 299), (701, 299)]
    for start, length in pieces:
        for t in range(length - 1):
            arr[start + t] = rng.int(-10, 10)
        arr[start + length - 1] = target - sum(arr[start:start + length - 1])
    for sep in (100, 400, 700):
        arr[sep] = rng.int(-1_000_000, 1_000_000)
    return {'nums': arr}


def max_row(rng):
    return {'nums': [1_000_000] * N}
