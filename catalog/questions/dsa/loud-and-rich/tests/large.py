"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def _shuffled(rng, count):
    items = list(range(count))
    rng.shuffle(items)
    return items


def random_dag(rng):
    # A hidden money order over everyone. About 3 percent of the richer-poorer pairs are listed.
    order = _shuffled(rng, N)
    quiet = _shuffled(rng, N)
    richer = []
    for i in range(N):
        for j in range(i + 1, N):
            if rng.int(1, 100) <= 3:
                richer.append([order[i], order[j]])
    return {"richer": richer, "quiet": quiet}


def long_chain(rng):
    # One line of 500 people: each one is richer than the next.
    order = _shuffled(rng, N)
    quiet = _shuffled(rng, N)
    richer = [[order[i], order[i + 1]] for i in range(N - 1)]
    return {"richer": richer, "quiet": quiet}


def full_order(rng):
    # Every richer-poorer pair is listed, which is the largest the input allows.
    order = _shuffled(rng, N)
    quiet = _shuffled(rng, N)
    richer = [[order[i], order[j]] for i in range(N) for j in range(i + 1, N)]
    return {"richer": richer, "quiet": quiet}
