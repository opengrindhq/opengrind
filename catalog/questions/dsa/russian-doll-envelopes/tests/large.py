"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_boxes(rng):
    return {"envelopes": [[rng.int(1, 100_000), rng.int(1, 100_000)] for _ in range(N)]}


def shuffled_chain(rng):
    # Every envelope fits inside the next once sorted, so the whole list nests.
    envelopes = [[i + 1, i + 1] for i in range(N)]
    rng.shuffle(envelopes)
    return {"envelopes": envelopes}


def same_box(rng):
    # Every envelope at the limit and identical: none can nest inside another.
    return {"envelopes": [[100_000, 100_000] for _ in range(N)]}
