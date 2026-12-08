# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def random_dense(rng):
    n = 100
    capacity = []
    for i in range(n):
        row = []
        for j in range(n):
            value = rng.int(0, 10000)
            row.append(0 if i == j or value < 6000 else value)
        capacity.append(row)
    return {'capacity': capacity, 'source': 0, 'sink': n - 1}


def complete_full(rng):
    # Every link at the limit: the answer is the source's total outflow.
    n = 100
    capacity = [[0 if i == j else 10000 for j in range(n)] for i in range(n)]
    return {'capacity': capacity, 'source': 0, 'sink': n - 1}


def long_chain(rng):
    # A single line of links from source to sink; the answer is the narrowest link.
    n = 100
    capacity = [[0] * n for _ in range(n)]
    for i in range(n - 1):
        capacity[i][i + 1] = rng.int(1, 10000)
    return {'capacity': capacity, 'source': 0, 'sink': n - 1}
