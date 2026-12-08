"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_enter(rng):
    return {"s": "E" * 50}


def random_day(rng):
    chars = []
    occupied = 0
    for _ in range(50):
        if occupied == 0 or rng.int(0, 1) == 0:
            chars.append("E")
            occupied += 1
        else:
            chars.append("L")
            occupied -= 1
    return {"s": "".join(chars)}


def random_busy(rng):
    chars = []
    occupied = 0
    for _ in range(50):
        if occupied == 0 or rng.int(0, 2) != 0:
            chars.append("E")
            occupied += 1
        else:
            chars.append("L")
            occupied -= 1
    return {"s": "".join(chars)}
