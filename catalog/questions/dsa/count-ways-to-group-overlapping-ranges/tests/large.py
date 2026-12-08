"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_ranges(rng):
    # Short ranges at random places across a billion numbers: most stay apart, so many clusters form.
    ranges = []
    for _ in range(N):
        start = rng.int(0, 999_000_000)
        ranges.append([start, start + rng.int(0, 10_000)])
    return {"ranges": ranges}


def long_chain(rng):
    # Each range shares its end number with the next start, so every range is in one cluster.
    return {"ranges": [[i, i + 1] for i in range(N)]}


def spaced_shuffled(rng):
    # Disjoint ranges of ten thousand numbers each, touching end to start but sharing no number, the last one ending at the top limit, in random order.
    ranges = [[10_000 * i + 1, 10_000 * i + 10_000] for i in range(N)]
    rng.shuffle(ranges)
    return {"ranges": ranges}
