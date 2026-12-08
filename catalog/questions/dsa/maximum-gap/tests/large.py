"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    # Values spread over the whole range, so the steps are small and uneven.
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def large_clustered(rng):
    # Two clusters, one at each end of the range: the biggest step is the one that crosses the empty middle.
    nums = []
    for _ in range(N):
        if rng.int(0, 1) == 0:
            nums.append(rng.int(0, 100))
        else:
            nums.append(rng.int(999_999_900, 1_000_000_000))
    return {"nums": nums}


def large_duplicates(rng):
    # Only ten different values, so almost every neighbour is a repeat.
    return {"nums": [rng.int(0, 9) for _ in range(N)]}
