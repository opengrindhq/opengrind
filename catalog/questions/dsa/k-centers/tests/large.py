N = 12


def random_matrix(rng):
    d = [[0] * N for _ in range(N)]
    for i in range(N):
        for j in range(i + 1, N):
            v = rng.int(1, 10000)
            d[i][j] = v
            d[j][i] = v
    return {'dist': d, 'k': rng.int(1, N)}


def spread_line(rng):
    pos = [rng.int(0, 10000) for _ in range(N)]
    return {'dist': [[abs(a - b) for b in pos] for a in pos], 'k': 4}


def full_matrix(rng):
    return {'dist': [[0 if i == j else 10000 for j in range(N)] for i in range(N)], 'k': 5}
