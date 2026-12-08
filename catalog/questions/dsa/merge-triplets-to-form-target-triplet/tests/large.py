"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    triplets = [[rng.int(1, 1000), rng.int(1, 1000), rng.int(1, 1000)] for _ in range(N)]
    target = [rng.int(900, 1000), rng.int(900, 1000), rng.int(900, 1000)]
    return {"triplets": triplets, "target": target}


def large_skewed(rng):
    # Almost every triplet is tiny, and one at the top of the range sits at the target.
    triplets = [[1, 1, 1] for _ in range(N - 1)] + [[1000, 1000, 1000]]
    rng.shuffle(triplets)
    return {"triplets": triplets, "target": [1000, 1000, 1000]}


def large_no_fit(rng):
    # Every triplet is over the target in every spot, so nothing can ever be merged into it.
    triplets = [[rng.int(501, 1000), rng.int(501, 1000), rng.int(501, 1000)] for _ in range(N)]
    return {"triplets": triplets, "target": [500, 500, 500]}
