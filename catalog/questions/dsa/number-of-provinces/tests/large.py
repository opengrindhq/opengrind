"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def _identity():
    return [[1 if i == j else 0 for j in range(N)] for i in range(N)]


def _link(m, a, b):
    m[a][b] = 1
    m[b][a] = 1


def long_path(rng):
    # One chain: city 0 is at the far end, so labels must travel against the scan order.
    m = _identity()
    order = list(range(1, N)) + [0]
    for a, b in zip(order, order[1:]):
        _link(m, a, b)
    return {"is_connected": m}


def all_apart(rng):
    return {"is_connected": _identity()}


def random_sparse(rng):
    m = _identity()
    for i in range(N):
        for j in range(i + 1, N):
            if rng.int(1, 100) <= 1:
                _link(m, i, j)
    return {"is_connected": m}


def random_dense(rng):
    m = _identity()
    for i in range(N):
        for j in range(i + 1, N):
            if rng.int(1, 100) <= 50:
                _link(m, i, j)
    return {"is_connected": m}


def hub_and_loners(rng):
    # City 0 links to the first 100 cities; the rest stand alone.
    m = _identity()
    for j in range(1, 101):
        _link(m, 0, j)
    return {"is_connected": m}


def groups_of_fifteen(rng):
    # Cities are linked within blocks of 15; the blocks never meet.
    m = _identity()
    for i in range(N):
        for j in range(i + 1, N):
            if i // 15 == j // 15:
                _link(m, i, j)
    return {"is_connected": m}
