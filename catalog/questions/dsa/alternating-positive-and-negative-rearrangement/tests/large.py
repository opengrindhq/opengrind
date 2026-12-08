"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_mix(rng):
    # Small mixed values keep the stored answer short; the signs still mix throughout.
    return {"arr": [rng.int(-9, 9) for _ in range(N)]}


def random_skew(rng):
    # About four in five values are non-negative, so the negatives run out long before the rest.
    out = []
    for _ in range(N):
        if rng.int(1, 5) <= 4:
            out.append(rng.int(0, 9))
        else:
            out.append(-rng.int(1, 9))
    return {"arr": out}


def all_negative(rng):
    # No non-negative values at all: the answer is the input in its original order.
    return {"arr": [-rng.int(1, 9) for _ in range(N)]}


def alternating_extreme(rng):
    # Top and bottom limits in turn, so the signs alternate across the whole array.
    return {"arr": [1_000_000_000 if i % 2 == 0 else -1_000_000_000 for i in range(N)]}
