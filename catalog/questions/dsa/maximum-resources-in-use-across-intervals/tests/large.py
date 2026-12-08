"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_spans(rng):
    starts = []
    ends = []
    counts = []
    for _ in range(N):
        s = rng.int(0, 999_999_999)
        e = min(s + rng.int(1, 1_000_000), 1_000_000_000)
        starts.append(s)
        ends.append(e)
        counts.append(rng.int(0, 10_000))
    return {"starts": starts, "ends": ends, "counts": counts}


def staggered_tiles(rng):
    # Each interval overlaps only a few neighbours, so the running total keeps changing.
    starts = [i * 9_000 for i in range(N)]
    ends = [s + 20_000 for s in starts]
    counts = [rng.int(1, 10_000) for _ in range(N)]
    return {"starts": starts, "ends": ends, "counts": counts}


def full_overlap(rng):
    # Every interval spans the whole range at the limit: the largest possible answer, 100,000 x 10,000.
    return {"starts": [0] * N, "ends": [1_000_000_000] * N, "counts": [10_000] * N}
