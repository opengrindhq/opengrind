"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100000
LIMIT = 1000000000


def descending_row(rng):
    vals = [rng.int(-LIMIT, LIMIT) for _ in range(N)]
    vals.sort(reverse=True)
    return {"nums": vals}


def shuffled_row(rng):
    vals = [rng.int(-LIMIT, LIMIT) for _ in range(N)]
    rng.shuffle(vals)
    return {"nums": vals}


def descending_with_break(rng):
    # Sorted from largest down, then two neighbours in the middle swapped so one step rises.
    vals = [rng.int(-LIMIT, LIMIT) for _ in range(N)]
    vals.sort(reverse=True)
    mid = N // 2
    vals[mid - 1], vals[mid] = vals[mid], vals[mid - 1]
    return {"nums": vals}
