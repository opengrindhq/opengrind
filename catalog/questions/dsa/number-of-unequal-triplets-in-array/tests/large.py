"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def big_distinct(rng):
    # 100 different values, shuffled, so every set of three positions qualifies.
    return {"nums": rng.sample(range(1, 1001), 100)}


def big_random(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(100)]}


def big_one_stray(rng):
    # One value differs from the other 99, so only two values appear and no triple qualifies.
    return {"nums": [5] * 99 + [6]}


def big_two_values(rng):
    # Only the two limit values appear, so no triple can hold three different values.
    return {"nums": [1000 if rng.int(0, 1) else 1 for _ in range(100)]}
