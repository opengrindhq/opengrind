"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20000


def random_pairs(rng):
    return {"tops": [rng.int(1, 6) for _ in range(N)], "bottoms": [rng.int(1, 6) for _ in range(N)]}


def one_value_plenty(rng):
    # One number is on every domino; the other half of each domino is random.
    shared = rng.int(1, 6)
    tops, bottoms = [], []
    for _ in range(N):
        other = rng.int(1, 6)
        if rng.int(0, 1):
            tops.append(shared)
            bottoms.append(other)
        else:
            tops.append(other)
            bottoms.append(shared)
    return {"tops": tops, "bottoms": bottoms}


def all_six(rng):
    return {"tops": [6] * N, "bottoms": [6] * N}
