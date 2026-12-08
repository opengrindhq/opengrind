"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_clock(rng):
    # A real time with one to three of its digits hidden, so at least one completion exists.
    hour = rng.int(0, 23)
    minute = rng.int(0, 59)
    digits = [str(hour // 10), str(hour % 10), str(minute // 10), str(minute % 10)]
    for i in rng.sample([0, 1, 2, 3], rng.int(1, 3)):
        digits[i] = "?"
    return {"time": digits[0] + digits[1] + ":" + digits[2] + digits[3]}


def heavy_mask_clock(rng):
    # A real time with exactly three of its four digits hidden.
    hour = rng.int(0, 23)
    minute = rng.int(0, 59)
    digits = [str(hour // 10), str(hour % 10), str(minute // 10), str(minute % 10)]
    for i in rng.sample([0, 1, 2, 3], 3):
        digits[i] = "?"
    return {"time": digits[0] + digits[1] + ":" + digits[2] + digits[3]}
