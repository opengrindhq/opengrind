"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 10_000


def _expand(counts):
    # Turns per-value counts into a sorted list, so the generators never need a sort.
    out = []
    for value in range(len(counts)):
        if counts[value]:
            out.extend([value] * counts[value])
    return out


def random_sorted(rng):
    counts = [0] * (TOP + 1)
    for _ in range(N):
        counts[rng.int(1, TOP)] += 1
    return {"nums": _expand(counts)}


def crowded(rng):
    # Only about sixty distinct values, so most positions share their value with many others.
    counts = [0] * (TOP + 1)
    for _ in range(N):
        counts[rng.int(1, 60)] += 1
    return {"nums": _expand(counts)}


def two_extremes(rng):
    # Half the values are 1 and half are 10,000: the largest possible gaps.
    counts = [0] * (TOP + 1)
    low = rng.int(40_000, 60_000)
    counts[1] = low
    counts[TOP] = N - low
    return {"nums": _expand(counts)}
