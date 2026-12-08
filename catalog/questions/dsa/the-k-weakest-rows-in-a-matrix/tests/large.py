"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 100
N = 100


def random_rows(rng):
    rows = []
    for _ in range(M):
        guards = rng.int(0, N)
        rows.append([1] * guards + [0] * (N - guards))
    return {"mat": rows, "k": rng.int(1, M)}


def shuffled_counts(rng):
    # Every count from 0 to 99 appears once, in a random order, so the ranking is complete.
    counts = list(range(M))
    rng.shuffle(counts)
    rows = [[1] * c + [0] * (N - c) for c in counts]
    return {"mat": rows, "k": rng.int(1, M)}


def tied_rows(rng):
    # Only three distinct counts, so most rows tie and the row index decides.
    rows = []
    for _ in range(M):
        guards = rng.int(0, 2) * 50
        rows.append([1] * guards + [0] * (N - guards))
    return {"mat": rows, "k": rng.int(1, M)}
