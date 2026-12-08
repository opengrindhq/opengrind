"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def big_random(rng):
    return {"possible": [rng.int(0, 1) for _ in range(N)]}


def big_ones(rng):
    # Every level can be cleared, so Alice needs a bit over half of them.
    return {"possible": [1] * N}


def big_late(rng):
    # Impossible levels first, then clearable ones: Alice never catches up before the last level.
    return {"possible": [0] * (N // 2) + [1] * (N // 2)}
