"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def mid_run(rng):
    return {"n": rng.int(10, 999)}


def cap_run(rng):
    # The longest allowed run.
    return {"n": 10000}


def near_cap(rng):
    return {"n": rng.int(9000, 9999)}


def big_run(rng):
    return {"n": rng.int(1000, 4000)}
