"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_intervals(rng):
    out = []
    for _ in range(N):
        a = rng.int(-50_000, 49_999)
        b = rng.int(a + 1, 50_000)
        out.append([a, b])
    return {"intervals": out}


def touching_chain(rng):
    # Each interval ends exactly where the next one starts, so every one of them can stay.
    out = [[-50_000 + i, -49_999 + i] for i in range(N)]
    rng.shuffle(out)
    return {"intervals": out}


def all_same(rng):
    return {"intervals": [[0, 1] for _ in range(N)]}


def all_through_zero(rng):
    out = []
    for _ in range(N):
        out.append([rng.int(-50_000, -1), rng.int(1, 50_000)])
    return {"intervals": out}
