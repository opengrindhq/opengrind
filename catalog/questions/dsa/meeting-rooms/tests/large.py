"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000


def disjoint_large(rng):
    # Meeting i runs from 2i to 2i+1, so no two touch or overlap. Shuffled, so order carries no hint.
    meetings = [[2 * i, 2 * i + 1] for i in range(N)]
    rng.shuffle(meetings)
    return {"intervals": meetings}


def overlap_last(rng):
    # Same layout as disjoint_large, but the last meeting starts before the one before it ends.
    meetings = [[2 * i, 2 * i + 1] for i in range(N)]
    meetings[-1] = [2 * (N - 2), 2 * (N - 1) + 1]
    rng.shuffle(meetings)
    return {"intervals": meetings}


def random_dense(rng):
    out = []
    for _ in range(N):
        start = rng.int(0, 999_000)
        out.append([start, start + rng.int(1, 1000)])
    return {"intervals": out}
