"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _matrix(rng, n, celebrity):
    graph = [[rng.int(0, 1) for _ in range(n)] for _ in range(n)]
    for i in range(n):
        graph[i][i] = 1
    if celebrity is not None:
        for i in range(n):
            if i != celebrity:
                graph[i][celebrity] = 1
                graph[celebrity][i] = 0
    return {"graph": graph}


def random_small(rng):
    return _matrix(rng, rng.int(2, 8), None)


def celebrity_mid(rng):
    n = rng.int(3, 30)
    return _matrix(rng, n, rng.int(0, n - 1))


def celebrity_max(rng):
    return _matrix(rng, 100, rng.int(0, 99))


def random_max(rng):
    return _matrix(rng, 100, None)
