"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def sparse_towns(rng):
    # About a third of the possible roads exist, with random lengths; the rest are -1.
    matrix = []
    for i in range(N):
        row = []
        for j in range(N):
            if i == j:
                row.append(rng.int(0, 1000))
            elif rng.int(0, 9) < 3:
                row.append(rng.int(0, 1000))
            else:
                row.append(-1)
        matrix.append(row)
    return {"matrix": matrix}


def chain_towns(rng):
    # Town i has a road only to town i + 1, each 1000 long: the far corner is 99,000 away.
    matrix = [[-1] * N for _ in range(N)]
    for i in range(N):
        matrix[i][i] = 0
    for i in range(N - 1):
        matrix[i][i + 1] = 1000
    return {"matrix": matrix}


def zero_towns(rng):
    # Every road is free, so every reachable pair is 0 apart.
    return {"matrix": [[0] * N for _ in range(N)]}
