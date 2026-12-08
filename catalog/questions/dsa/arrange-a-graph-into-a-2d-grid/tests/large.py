"""Generators for the grid tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Every graph is built from a grid of known shape with its labels shuffled, so the input is always a valid grid."""


def _grid_graph(rng, rows, cols):
    n = rows * cols
    labels = list(range(n))
    rng.shuffle(labels)
    edges = []
    for i in range(rows):
        for j in range(cols):
            a = labels[i * cols + j]
            if j + 1 < cols:
                b = labels[i * cols + j + 1]
                edges.append([min(a, b), max(a, b)])
            if i + 1 < rows:
                b = labels[(i + 1) * cols + j]
                edges.append([min(a, b), max(a, b)])
    rng.shuffle(edges)
    return {"n": n, "edges": edges}


def one_by_two(rng):
    return _grid_graph(rng, 1, 2)


def two_by_two(rng):
    return _grid_graph(rng, 2, 2)


def two_by_three(rng):
    return _grid_graph(rng, 2, 3)


def three_by_five(rng):
    return _grid_graph(rng, 3, 5)


def six_by_one(rng):
    return _grid_graph(rng, 6, 1)


def four_by_four(rng):
    return _grid_graph(rng, 4, 4)


def five_by_five(rng):
    return _grid_graph(rng, 5, 5)


def three_by_twenty(rng):
    return _grid_graph(rng, 3, 20)


def two_by_thirty(rng):
    return _grid_graph(rng, 2, 30)


def one_by_seven(rng):
    return _grid_graph(rng, 1, 7)


def large_square(rng):
    return _grid_graph(rng, 223, 224)


def large_thin(rng):
    return _grid_graph(rng, 2, 25000)


def large_path(rng):
    return _grid_graph(rng, 1, 50000)
