# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 16
MAX_LEG = 10**9


def random_16(rng):
    return {'dist': [[0 if i == j else rng.int(0, MAX_LEG) for j in range(N)] for i in range(N)]}


def symmetric_16(rng):
    d = [[0] * N for _ in range(N)]
    for i in range(N):
        for j in range(i + 1, N):
            v = rng.int(0, MAX_LEG)
            d[i][j] = v
            d[j][i] = v
    return {'dist': d}


def full_16(rng):
    # Every leg at the limit: the largest possible answer, 16 x 10^9.
    return {'dist': [[0 if i == j else MAX_LEG for j in range(N)] for i in range(N)]}
