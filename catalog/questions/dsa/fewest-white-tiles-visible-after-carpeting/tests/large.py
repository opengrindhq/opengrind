"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_floor(rng):
    floor = "".join("1" if rng.int(0, 1) else "0" for _ in range(1000))
    return {"floor": floor, "num_carpets": rng.int(1, 40), "carpet_len": rng.int(1, 30)}


def all_white(rng):
    # Every tile is white, and the most carpets allowed each cover a single tile.
    return {"floor": "1" * 1000, "num_carpets": 1000, "carpet_len": 1}


def whole_floor(rng):
    floor = "".join("1" if rng.int(0, 2) else "0" for _ in range(1000))
    # Each carpet is as long as the whole floor, so one carpet alone covers everything.
    return {"floor": floor, "num_carpets": 1000, "carpet_len": 1000}
